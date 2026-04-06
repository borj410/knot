using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;

namespace KnotBackend.shared.Domain.Repositories
{
    /// <summary>
    /// Base EF Core implementation of <see cref="IAsyncRepository{TEntity}"/>.
    /// </summary>
    public abstract class BaseRepository<TEntity> : IAsyncRepository<TEntity> where TEntity : class
    {
        protected readonly AppDbContext Context;
        
        protected BaseRepository(AppDbContext context)
        {
            Context = context;
        }

        /// <summary>
        /// Finds an entity by ID. Override this to include related data (Eager Loading).
        /// </summary>
        public virtual async Task<TEntity> GetByIdAsync(int id)
        {
            return await Context.Set<TEntity>().FindAsync(id);
        }

        /// <summary>
        /// Lists all entities. Override this for custom filtering or including navigation properties.
        /// </summary>
        public virtual async Task<IEnumerable<TEntity>> ListAsync()
        {
            return await Context.Set<TEntity>().ToListAsync();
        }

        /// <summary>
        /// Tracks a new entity. Remember to call UnitOfWork.CompleteAsync() to persist changes.
        /// </summary>
        public async Task AddAsync(TEntity entity)
        {
            await Context.Set<TEntity>().AddAsync(entity);
        }

        /// <summary>
        /// Marks an entity for deletion. Changes are only committed after UnitOfWork.CompleteAsync().
        /// </summary>
        public Task DeleteAsync(TEntity entity) 
        {
            Context.Set<TEntity>().Remove(entity);
            return Task.CompletedTask; 
        }
        
        /// <summary>
        /// Marks an entity as Modified. Changes are only committed after UnitOfWork.CompleteAsync().
        /// </summary>
        public Task UpdateAsync(TEntity entity)
        {
            Context.Set<TEntity>().Update(entity);
            return Task.CompletedTask;
        }
        
        /// <summary>
        /// Checks for existence by ID using EF.Property to target the "Id" field dynamically.
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await Context.Set<TEntity>().AnyAsync(e => EF.Property<int>(e, "Id") == id);
        }
    }
}