namespace KnotBackend.shared.Domain.Repositories
{
    /// <summary>
    /// Generic contract for asynchronous data access operations.
    /// </summary>
    /// <typeparam name="TEntity">Domain entity type.</typeparam>
    public interface IAsyncRepository<TEntity> where TEntity : class
    {
        /// <summary>
        /// Retrieves an entity by its unique identifier. Returns null if not found.
        /// </summary>
        Task<TEntity?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all entities of this type.
        /// </summary>
        Task<IEnumerable<TEntity>> ListAsync();

        /// <summary>
        /// Adds a new entity to the tracking context.
        /// </summary>
        Task AddAsync(TEntity entity);

        /// <summary>
        /// Marks an entity for removal.
        /// </summary>
        Task DeleteAsync(TEntity entity); 
        
        /// <summary>
        /// Marks an existing entity as modified.
        /// </summary>
        Task UpdateAsync(TEntity entity);

        /// <summary>
        /// Checks if an entity exists by its ID.
        /// </summary>
        Task<bool> ExistsAsync(int id);
    }
}