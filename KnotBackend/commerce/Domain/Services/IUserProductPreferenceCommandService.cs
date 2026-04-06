using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Services;

public interface IUserProductPreferenceCommandService
{
    Task AddPreferenceAsync(int userCustomerId, int productId, UserProductPreferenceType type);
    Task RemovePreferenceAsync(int userCustomerId, int productId, UserProductPreferenceType type);
}