using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Model.ValueObjects;
using KnotBackend.notifications.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.CommandServices
{
    public class OrderCommandService : IOrderCommandService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly INotificationCommandService _notificationCommandService;
        private readonly IUnitOfWork _unitOfWork;

        public OrderCommandService(
            IOrderRepository orderRepository,
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            INotificationCommandService notificationCommandService,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _notificationCommandService = notificationCommandService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Creates an order from the user's cart, updates stock, clears cart items,
        /// and distributes gross revenue to each seller (customer or admin).
        /// </summary>
        public async Task<Order> Handle(CreateOrderCommand command)
        {
            var user = await _userCustomerContextFacade.GetUserCustomerProfileById(command.UserCustomerId);
            if (user == null)
            {
                throw new ArgumentException($"UserCustomer with ID {command.UserCustomerId} not found.");
            }

            var cartItems = (await _cartItemRepository.GetCartItemsByUserIdAsync(command.UserCustomerId)).ToList();
            if (!cartItems.Any())
            {
                throw new ArgumentException($"Cart for user {command.UserCustomerId} is empty.");
            }

            Shipping? shipping = null;
            if (command.IsDelivery)
            {
                if (command.ShippingDetails == null)
                {
                    throw new ArgumentException("Shipping details are required for delivery orders.");
                }

                shipping = new Shipping(
                    command.ShippingDetails.Address,
                    command.ShippingDetails.City,
                    command.ShippingDetails.District,
                    command.ShippingDetails.Reference);
            }
            else if (command.ShippingDetails != null)
            {
                throw new ArgumentException("Shipping details must be null when delivery is false.");
            }

            var orderItems = new List<OrderItem>();
            // Accumulates gross revenue (sale price * quantity) by seller.
            var revenueBySeller = new Dictionary<int, decimal>();
            foreach (var cartItem in cartItems)
            {
                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null || !product.IsActive)
                {
                    throw new InvalidOperationException($"Product {cartItem.ProductId} is no longer available.");
                }

                if (product.Stock < cartItem.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'.");
                }

                var seller = await _userCustomerContextFacade.GetUserCustomerProfileById(product.SellerId);
                var sellerAdmin = seller == null
                    ? await _userAdminContextFacade.GetUserAdminProfileById(product.SellerId)
                    : null;
                var sellerName = seller?.Display ?? sellerAdmin?.Display ?? $"Seller {product.SellerId}";

                var orderItem = new OrderItem(
                    product.Id,
                    product.Name,
                    sellerName,
                    product.SalePrice,
                    product.Image,
                    cartItem.Quantity);

                orderItems.Add(orderItem);

                var itemRevenue = product.SalePrice * cartItem.Quantity;
                if (revenueBySeller.ContainsKey(product.SellerId))
                {
                    revenueBySeller[product.SellerId] += itemRevenue;
                }
                else
                {
                    revenueBySeller[product.SellerId] = itemRevenue;
                }

                product.DecreaseStock(cartItem.Quantity);
                await _productRepository.UpdateAsync(product);

                await _notificationCommandService.Handle(new CreateNotificationCommand(
                    product.SellerId,
                    ENotificationType.ProductSold,
                    DateTime.UtcNow,
                    "Product sold",
                    $"{cartItem.Quantity} unit(s) of your product '{product.Name}' has been sold."
                ));

                if (product.Stock == 0)
                {
                    await _notificationCommandService.Handle(new CreateNotificationCommand(
                        product.SellerId,
                        ENotificationType.ProductOutOfStock,
                        DateTime.UtcNow,
                        "Product out of stock",
                        $"Your product '{product.Name}' has run out of stock."
                    ));
                }
            }

            var order = new Order(
                command.UserCustomerId,
                command.UserEmail,
                command.UserPhone,
                command.UserFullName,
                command.RecipientName,
                command.IsDelivery,
                shipping,
                orderItems,
                command.Status);

            await _orderRepository.AddAsync(order);

            foreach (var cartItem in cartItems)
            {
                await _cartItemRepository.DeleteAsync(cartItem);
            }

            foreach (var sellerRevenue in revenueBySeller)
            {
                // First try customer seller, then fallback to admin seller.
                var updatedCustomer = await _userCustomerContextFacade
                    .AddCapitalToUserCustomerAsync(sellerRevenue.Key, sellerRevenue.Value);

                if (updatedCustomer)
                {
                    continue;
                }

                var updatedAdmin = await _userAdminContextFacade
                    .AddCapitalToUserAdminAsync(sellerRevenue.Key, sellerRevenue.Value);

                if (!updatedAdmin)
                {
                    throw new InvalidOperationException($"Seller with ID {sellerRevenue.Key} was not found.");
                }
            }

            await _unitOfWork.CompleteAsync();
            return order;
        }

        public async Task<Order?> Handle(UpdateOrderStatusCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order == null)
            {
                return null;
            }

            if (!TryParseOrderStatus(command.Status, out var newStatus))
            {
                throw new ArgumentException("Order status must be one of: pending, in progress, delivered.");
            }

            order.UpdateStatus(newStatus);
            await _orderRepository.UpdateAsync(order);

            await _notificationCommandService.Handle(new CreateNotificationCommand(
                order.UserCustomerId,
                ENotificationType.OrderStatus,
                DateTime.UtcNow,
                "Order status updated",
                $"Your order '{order.Code}' is now '{newStatus}'."
            ));

            await _unitOfWork.CompleteAsync();
            return order;
        }

        private static bool TryParseOrderStatus(string value, out OrderStatus status)
        {
            status = OrderStatus.Pending;
            if (string.IsNullOrWhiteSpace(value)) return false;

            var normalized = value.Trim().ToLowerInvariant().Replace(" ", string.Empty);
            return normalized switch
            {
                "pending" => Set(out status, OrderStatus.Pending),
                "inprogress" => Set(out status, OrderStatus.InProgress),
                "delivered" => Set(out status, OrderStatus.Delivered),
                _ => false
            };
        }

        private static bool Set(out OrderStatus target, OrderStatus value)
        {
            target = value;
            return true;
        }
    }
}
