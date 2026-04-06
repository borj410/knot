using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories
{
    public class CartItemRepository : BaseRepository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<CartItem?> GetByIdAsync(int id)
        {
            return await Context.CartItems.FirstOrDefaultAsync(ci => ci.Id == id);
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsByUserIdAsync(int userCustomerId)
        {
            return await Context.CartItems
                .Where(ci => ci.UserCustomerId == userCustomerId)
                .ToListAsync();
        }

        public async Task<CartItem?> FindByProductAndUserAsync(int productId, int userCustomerId)
        {
            return await Context.CartItems
                .FirstOrDefaultAsync(ci => ci.ProductId == productId && ci.UserCustomerId == userCustomerId);
        }

        public new async Task AddAsync(CartItem cartItem)
        {
            await Context.CartItems.AddAsync(cartItem);
        }

        public new async Task UpdateAsync(CartItem cartItem)
        {
            Context.Entry(cartItem).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public new async Task DeleteAsync(CartItem cartItem)
        {
            Context.CartItems.Remove(cartItem);
            await Task.CompletedTask;
        }
    }
}
