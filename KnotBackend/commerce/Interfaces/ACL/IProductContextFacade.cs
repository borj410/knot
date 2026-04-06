namespace KnotBackend.commerce.Interfaces.ACL
{
    public interface IProductContextFacade
    {
        Task ForceDeactivateBySellerIdAsync(int sellerId, int anonymizedSellerId);
    }
}
