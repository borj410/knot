using KnotBackend.commerce.Domain.Model.ValueObjects;

namespace KnotBackend.commerce.Domain.Model.Entities;

public class UserProductPreference
{
    public int Id { get; private set; }
    public int UserCustomerId { get; private set; }
    public int ProductId { get; private set; }
    public UserProductPreferenceType Type { get; private set; }

    protected UserProductPreference() { }

    public UserProductPreference(int userCustomerId, int productId, UserProductPreferenceType type)
    {
        if (userCustomerId <= 0) throw new ArgumentOutOfRangeException(nameof(userCustomerId), "UserCustomerId must be positive.");
        if (productId <= 0) throw new ArgumentOutOfRangeException(nameof(productId), "ProductId must be positive.");

        UserCustomerId = userCustomerId;
        ProductId = productId;
        Type = type;
    }
}