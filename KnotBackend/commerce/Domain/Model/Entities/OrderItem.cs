using KnotBackend.commerce.Domain.Model.Aggregates; 

namespace KnotBackend.commerce.Domain.Model.Entities
{
    public class OrderItem
    {
        public int Id { get; private set; } 

        public int ProductId { get; private set; } 
       
        public string ProductName { get; private set; }

        public string ProductSeller { get; private set; }

        public decimal ProductPrice { get; private set; } 

        public string ProductImage { get; private set; } 

        public int Quantity { get; private set; } 

        public decimal ItemTotal { get; private set; } 

        public int OrderId { get; private set; } 

        public Order Order { get; private set; } 

        protected OrderItem() { }

        public OrderItem(int productId, string productName, string productSeller, decimal productPrice, string productImage, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName), "Product title cannot be empty.");
            if (string.IsNullOrWhiteSpace(productSeller)) throw new ArgumentNullException(nameof(productSeller), "Product author cannot be empty.");
            if (productPrice <= 0) throw new ArgumentOutOfRangeException(nameof(productPrice), "Product price must be positive.");
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");

            ProductId = productId;
            ProductName = productName;
            ProductSeller = productSeller;
            ProductPrice = productPrice;
            ProductImage = productImage;
            Quantity = quantity;
            ItemTotal = quantity * productPrice;
        }

        internal void SetOrder(Order order)
        {
            Order = order;
            OrderId = order.Id; 
        }
    }
}
