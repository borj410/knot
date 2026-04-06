using KnotBackend.commerce.Domain.Model.Aggregates;

namespace KnotBackend.commerce.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<Order?> GetOrderByCodeAsync(string code);
        Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userCustomerId);
        Task<IEnumerable<Order>> FindAllAsync();
        Task AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(Order order);
    }
}
