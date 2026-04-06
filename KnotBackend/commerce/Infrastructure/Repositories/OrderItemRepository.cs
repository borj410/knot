using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories
{
    public class OrderItemRepository : BaseRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<OrderItem?> GetByIdAsync(int id)
        {
            return await Context.OrderItems.FirstOrDefaultAsync(oi => oi.Id == id);
        }

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            return await Context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();
        }
    }
}
