using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.CommandServices
{
    public class CartItemCommandService : ICartItemCommandService
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUnitOfWork _unitOfWork;

        public CartItemCommandService(
            ICartItemRepository cartItemRepository,
            IProductRepository productRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUnitOfWork unitOfWork)
        {
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _unitOfWork = unitOfWork;
        }

        public async Task<CartItem> Handle(CreateCartItemCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId);
            if (product == null || !product.IsActive)
            {
                throw new ArgumentException($"Product with ID {command.ProductId} not found.");
            }

            var userExists = await _userCustomerContextFacade.ExistsUserCustomerById(command.UserCustomerId);
            if (!userExists)
            {
                throw new ArgumentException($"UserCustomer with ID {command.UserCustomerId} not found.");
            }

            var existing = await _cartItemRepository.FindByProductAndUserAsync(command.ProductId, command.UserCustomerId);
            if (existing != null)
            {
                existing.UpdateQuantity(existing.Quantity + command.Quantity);
                await _cartItemRepository.UpdateAsync(existing);
                await _unitOfWork.CompleteAsync();
                return existing;
            }

            var cartItem = new CartItem(command.ProductId, command.Quantity, command.UserCustomerId);
            await _cartItemRepository.AddAsync(cartItem);
            await _unitOfWork.CompleteAsync();
            return cartItem;
        }

        public async Task<CartItem?> Handle(UpdateCartItemQuantityCommand command)
        {
            var cartItem = await _cartItemRepository.GetByIdAsync(command.CartItemId);
            if (cartItem == null || cartItem.UserCustomerId != command.UserCustomerId)
            {
                return null;
            }

            if (command.NewQuantity == 0)
            {
                await _cartItemRepository.DeleteAsync(cartItem);
                await _unitOfWork.CompleteAsync();
                return cartItem;
            }

            cartItem.UpdateQuantity(command.NewQuantity);
            await _cartItemRepository.UpdateAsync(cartItem);
            await _unitOfWork.CompleteAsync();
            return cartItem;
        }

        public async Task<bool> Handle(RemoveCartItemCommand command)
        {
            var cartItem = await _cartItemRepository.GetByIdAsync(command.CartItemId);
            if (cartItem == null || cartItem.UserCustomerId != command.UserCustomerId)
            {
                return false;
            }

            await _cartItemRepository.DeleteAsync(cartItem);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
