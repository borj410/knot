using KnotBackend.commerce.Domain.Model.Aggregates;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Domain.Model.ValueObjects;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.QueryServices
{
    public class RecommendationQueryService : IRecommendationQueryService
    {
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IProductRepository _productRepository;
        private readonly IUserProductPreferenceRepository _userProductPreferenceRepository;

        public RecommendationQueryService(
            IUserCustomerContextFacade userCustomerContextFacade,
            IProductRepository productRepository,
            IUserProductPreferenceRepository userProductPreferenceRepository)
        {
            _userCustomerContextFacade = userCustomerContextFacade;
            _productRepository = productRepository;
            _userProductPreferenceRepository = userProductPreferenceRepository;
        }

        public async Task<Recommendation> Handle(GetUserRecommendationsQuery query)
        {
            var user = await _userCustomerContextFacade.GetUserCustomerProfileById(query.UserCustomerId);
            if (user == null)
            {
                throw new ArgumentException($"UserCustomer with ID {query.UserCustomerId} not found.");
            }

            var preferences = await _userProductPreferenceRepository.GetByUserIdAsync(query.UserCustomerId);
            var favoriteProductIds = preferences
                .Where(p => p.Type == UserProductPreferenceType.Favorite)
                .Select(p => p.ProductId)
                .Distinct()
                .ToHashSet();

            var excludedProductIds = preferences
                .Where(p => p.Type == UserProductPreferenceType.Excluded)
                .Select(p => p.ProductId)
                .Distinct()
                .ToHashSet();

            var allProducts = await _productRepository.GetAllAsync();

            var favoriteCategories = allProducts
                .Where(p => favoriteProductIds.Contains(p.Id))
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            if (!favoriteCategories.Any())
            {
                return new Recommendation(query.UserCustomerId, new List<Product>());
            }

            var recommendedProducts = allProducts
                .Where(p => favoriteCategories.Contains(p.Category)
                            && !favoriteProductIds.Contains(p.Id)
                            && !excludedProductIds.Contains(p.Id))
                .ToList();

            return new Recommendation(query.UserCustomerId, recommendedProducts);
        }
    }
}
