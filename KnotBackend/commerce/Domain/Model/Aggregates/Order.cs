using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Model.Aggregates
{
    public class Order
    {
        public int Id { get; private set; }

        public string Code { get; private set; }

        public int UserCustomerId { get; private set; }

        public string UserEmail { get; private set; }

        public string UserPhone { get; private set; }

        public string UserFullName { get; private set; }

        public string RecipientName { get; private set; }


        public bool IsDelivery { get; private set; }

        public Shipping? Shipping { get; private set; }

        public decimal Total { get; private set; }

        public DateTime Date { get; private set; }

        public OrderStatus Status { get; private set; }

        private readonly List<OrderItem> _items = new List<OrderItem>();
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        protected Order()
        {
            Code = string.Empty;
            UserEmail = string.Empty;
            UserPhone = string.Empty;
            UserFullName = string.Empty;
            RecipientName = string.Empty;
            Status = OrderStatus.Pending;
            Total = 0;
            Date = DateTime.UtcNow;
        }

        public Order(
            int userCustomerId,
            string userEmail,
            string userPhone,
            string userFullName,
            string recipientName,
            bool isDelivery,
            Shipping? shipping,
            List<OrderItem> orderItems,
            OrderStatus status)
        {
            if (userCustomerId < 0) throw new ArgumentOutOfRangeException(nameof(userCustomerId), "UserCustomer ID must be positive.");
            if (string.IsNullOrWhiteSpace(userEmail)) throw new ArgumentNullException(nameof(userEmail), "User email cannot be empty.");
            if (string.IsNullOrWhiteSpace(userPhone)) throw new ArgumentNullException(nameof(userPhone), "User phone cannot be empty.");
            if (string.IsNullOrWhiteSpace(userFullName)) throw new ArgumentNullException(nameof(userFullName), "User full name cannot be empty.");
            if (string.IsNullOrWhiteSpace(recipientName)) throw new ArgumentNullException(nameof(recipientName), "Recipient Name cannot be empty.");
            if (orderItems == null || !orderItems.Any()) throw new ArgumentException("Order must contain at least one item.", nameof(orderItems));

            if (isDelivery && shipping == null) throw new ArgumentException("Shipping details are required for delivery orders.", nameof(shipping));
            if (!isDelivery && shipping != null) throw new ArgumentException("Shipping details should be null for non-delivery orders.", nameof(shipping));

            if (!Enum.IsDefined(typeof(OrderStatus), status))
            {
                throw new ArgumentException($"Order status must be one of the defined values in {nameof(OrderStatus)}.", nameof(status));
            }

            UserCustomerId = userCustomerId;
            UserEmail = userEmail;
            UserPhone = userPhone;
            UserFullName = userFullName;
            RecipientName = recipientName;
            Status = status;
            IsDelivery = isDelivery;
            Shipping = shipping;

            Code = GenerateOrderCode();
            Date = DateTime.UtcNow;

            Total = 0;
            foreach (var item in orderItems)
            {
                _items.Add(item);
                Total += item.ItemTotal;
                item.SetOrder(this);
            }
        }

        public static string GenerateOrderCode(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var result = new char[length];

            for (int i = 0; i < length; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }

            return new string(result);
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
        }
    }
}
