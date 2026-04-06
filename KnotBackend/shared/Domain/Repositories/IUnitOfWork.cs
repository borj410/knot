namespace KnotBackend.shared.Domain.Repositories
{
    /// <summary>
    /// Contract for the Unit of Work pattern.
    /// Coordinates multiple repository operations into a single atomic transaction.
    /// </summary>
    public interface IUnitOfWork
    {
        /// <summary>
        /// Persists all tracked changes to the database as a single transaction.
        /// </summary>
        Task CompleteAsync();
    }
}