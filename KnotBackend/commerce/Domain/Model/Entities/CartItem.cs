using KnotBackend.commerce.Domain.Model.Aggregates; 
using System; 
using System.ComponentModel.DataAnnotations; 

namespace KnotBackend.commerce.Domain.Model.Entities
{
    public class CartItem
    {
        public int Id { get; private set; } 

        public int ProductId { get; private set; }

        [Required(ErrorMessage = "EmptyField")]
        [Range(1, 5, ErrorMessage = "Quantity must be between 1 and 5.")] 
        public int Quantity { get; private set; } 

        public int UserCustomerId { get; private set; } 

        protected CartItem() { }

        public CartItem(int productId, int quantity, int userCustomerId)
        {
            if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId), "ProductId must be positive.");
            if (userCustomerId <= 0) throw new ArgumentOutOfRangeException(nameof(userCustomerId), "UserCustomer must be positive.");
            if (quantity < 1 || quantity > 5) 
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be between 1 and 5.");
            }

            ProductId = productId;
            Quantity = quantity;
            UserCustomerId = userCustomerId;
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity < 1 || newQuantity > 5) 
            {
                throw new ArgumentOutOfRangeException(nameof(newQuantity), "Quantity must be between 1 and 5.");
            }
            Quantity = newQuantity;
        }

        public void IncrementQuantity(int amount = 1)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to increment cannot be negative.");
            }
            Quantity = Math.Min(Quantity + amount, 5); 
        }

        public void DecrementQuantity(int amount = 1)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to decrement cannot be negative.");
            }
            Quantity = Math.Max(Quantity - amount, 1); 
        }
    }
}
