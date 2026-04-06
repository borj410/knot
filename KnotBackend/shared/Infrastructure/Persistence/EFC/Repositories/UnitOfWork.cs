namespace KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Asynchronously saves all pending changes in the database context.
    /// </summary>
    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}