using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.forums.Infrastructure.Repositories
{
    public class ForumRepository : BaseRepository<Forum>, IForumRepository
    {
        public ForumRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<Forum> GetByIdAsync(int id)
        {
            return await Context.Forums
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public override async Task<IEnumerable<Forum>> ListAsync()
        {
            return await Context.Forums
                .ToListAsync();
        }
        
        public async Task AddAsync(Forum entity)
        {
            await Context.Set<Forum>().AddAsync(entity);
        }
        
        public async Task<bool> ExistsAsync(int id)
        {
            return await Context.Set<Forum>().AnyAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Forum entity)
        {
            Context.Set<Forum>().Update(entity);
            await Task.CompletedTask;
        }
        
        public async Task DeleteAsync(Forum entity)
        {
            Context.Set<Forum>().Remove(entity);
            await Task.CompletedTask;
        }
        
        /// <summary>
        /// Returns a forum by ID including its members collection.
        /// </summary>
        public async Task<Forum> GetByIdWithMembersAsync(int id)
        {
            return await Context.Forums
                .Include(c => c.UserForums)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        
        /// <summary>
        /// Returns all forums owned by the specified user.
        /// </summary>
        public async Task<IEnumerable<Forum>> GetForumsByOwnerIdAsync(int ownerId)
        {
            return await Context.Forums
                .Where(c => c.OwnerId == ownerId)
                .ToListAsync();
        }
    }
}