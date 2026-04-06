using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetByCategoryAsync(Category category);
        Task<IEnumerable<Product>> GetBySellerIdAsync(int sellerId);
        Task<IEnumerable<Product>> GetAllBySellerIdAsync(int sellerId);
        Task<IEnumerable<Product>> GetAllDeletedAsync();
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<bool> ExistsByNameAndSellerAsync(string name, int sellerId);
    }
}
