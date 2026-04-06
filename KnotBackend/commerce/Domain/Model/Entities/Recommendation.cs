using KnotBackend.commerce.Domain.Model.Aggregates;

namespace KnotBackend.commerce.Domain.Model.Entities
{
    public class Recommendation
    {
        public int UserCustomerId { get; private set; }

        public IEnumerable<Product> RecommendedProducts { get; private set; }

        public Recommendation(int userCustomerId, IEnumerable<Product> recommendedProducts)
        {
            UserCustomerId = userCustomerId;
            RecommendedProducts = recommendedProducts ?? new List<Product>();
        }
    }
}
