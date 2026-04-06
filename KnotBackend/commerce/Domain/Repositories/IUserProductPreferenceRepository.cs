using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Repositories;

public interface IUserProductPreferenceRepository
{
    Task<IEnumerable<UserProductPreference>> GetByUserIdAsync(int userCustomerId);
    Task<UserProductPreference?> FindAsync(int userCustomerId, int productId, UserProductPreferenceType type);
    Task<bool> ExistsAsync(int userCustomerId, int productId, UserProductPreferenceType type);
    Task AddAsync(UserProductPreference preference);
    Task DeleteAsync(UserProductPreference preference);
}