using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<Product?> GetByIdAsync(int id)
        {
            return await Context.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await Context.Products
                .Where(p => p.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(Category category)
        {
            return await Context.Products
                .Where(p => p.Category == category && p.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetBySellerIdAsync(int sellerId)
        {
            return await Context.Products
                .Where(p => p.SellerId == sellerId && p.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllBySellerIdAsync(int sellerId)
        {
            return await Context.Products
                .IgnoreQueryFilters()
                .Where(p => p.SellerId == sellerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetAllDeletedAsync()
        {
            return await Context.Products
                .IgnoreQueryFilters()
                .Where(p => !p.IsActive)
                .ToListAsync();
        }

        public new async Task AddAsync(Product product)
        {
            await Context.Products.AddAsync(product);
        }

        public new async Task UpdateAsync(Product product)
        {
            Context.Entry(product).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public new async Task DeleteAsync(Product product)
        {
            Context.Entry(product).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public async Task<bool> ExistsByNameAndSellerAsync(string name, int sellerId)
        {
            return await Context.Products.AnyAsync(p =>
                p.Name.ToLower() == name.ToLower() &&
                p.SellerId == sellerId &&
                p.IsActive);
        }
    }
}
