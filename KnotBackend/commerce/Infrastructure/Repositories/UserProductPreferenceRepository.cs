using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;

namespace KnotBackend.commerce.Infrastructure.Repositories;

public class UserProductPreferenceRepository : BaseRepository<UserProductPreference>, IUserProductPreferenceRepository
{
    public UserProductPreferenceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<UserProductPreference>> GetByUserIdAsync(int userCustomerId)
    {
        return await Context.Set<UserProductPreference>()
            .Where(p => p.UserCustomerId == userCustomerId)
            .ToListAsync();
    }

    public async Task<UserProductPreference?> FindAsync(int userCustomerId, int productId, UserProductPreferenceType type)
    {
        return await Context.Set<UserProductPreference>()
            .FirstOrDefaultAsync(p => p.UserCustomerId == userCustomerId && p.ProductId == productId && p.Type == type);
    }

    public async Task<bool> ExistsAsync(int userCustomerId, int productId, UserProductPreferenceType type)
    {
        return await Context.Set<UserProductPreference>()
            .AnyAsync(p => p.UserCustomerId == userCustomerId && p.ProductId == productId && p.Type == type);
    }

    public new async Task AddAsync(UserProductPreference preference)
    {
        await Context.Set<UserProductPreference>().AddAsync(preference);
    }

    public new async Task DeleteAsync(UserProductPreference preference)
    {
        Context.Set<UserProductPreference>().Remove(preference);
        await Task.CompletedTask;
    }
}