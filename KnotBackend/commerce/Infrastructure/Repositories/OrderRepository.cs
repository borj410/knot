using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<Order?> GetByIdAsync(int id)
        {
            return await Context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order?> GetOrderByCodeAsync(string code)
        {
            return await Context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Code == code);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userCustomerId)
        {
            return await Context.Orders
                .Where(o => o.UserCustomerId == userCustomerId)
                .Include(o => o.Items)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> FindAllAsync()
        {
            return await Context.Orders
                .Include(o => o.Items)
                .ToListAsync();
        }

        public new async Task AddAsync(Order order)
        {
            await Context.Orders.AddAsync(order);
        }

        public new async Task UpdateAsync(Order order)
        {
            Context.Entry(order).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public new async Task DeleteAsync(Order order)
        {
            Context.Orders.Remove(order);
            await Task.CompletedTask;
        }
    }
}
