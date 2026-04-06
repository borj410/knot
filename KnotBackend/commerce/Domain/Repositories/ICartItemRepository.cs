using KnotBackend.commerce.Domain.Model.Entities;

namespace KnotBackend.commerce.Domain.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetByIdAsync(int id);
        Task<IEnumerable<CartItem>> GetCartItemsByUserIdAsync(int userCustomerId);
        Task<CartItem?> FindByProductAndUserAsync(int productId, int userCustomerId);
        Task AddAsync(CartItem cartItem);
        Task UpdateAsync(CartItem cartItem);
        Task DeleteAsync(CartItem cartItem);
    }
}
