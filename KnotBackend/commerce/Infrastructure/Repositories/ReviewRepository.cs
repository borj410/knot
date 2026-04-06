using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories
{
    public class ReviewRepository : BaseRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<Review?> GetByIdAsync(int id)
        {
            return await Context.Reviews
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await Context.Reviews
                .IgnoreQueryFilters()
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
        {
            return await Context.Reviews
                .IgnoreQueryFilters()
                .Where(r => r.ProductId == productId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userCustomerId)
        {
            return await Context.Reviews
                .IgnoreQueryFilters()
                .Where(r => r.UserCustomerId == userCustomerId)
                .ToListAsync();
        }

        public new async Task AddAsync(Review review)
        {
            await Context.Reviews.AddAsync(review);
        }

        public new async Task UpdateAsync(Review review)
        {
            Context.Reviews.Update(review);
            await Task.CompletedTask;
        }

        public new async Task DeleteAsync(Review review)
        {
            Context.Reviews.Remove(review);
            await Task.CompletedTask;
        }
    }
}
