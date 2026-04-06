using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IRecommendationQueryService
    {
        Task<Recommendation> Handle(GetUserRecommendationsQuery query);
    }
}
