namespace KnotBackend.commerce.Interfaces.REST.Resources
{
    public record RecommendationResource(
        int UserCustomerId,
        IEnumerable<ProductResource> RecommendedProducts
    );
}
