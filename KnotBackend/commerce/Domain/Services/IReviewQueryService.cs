using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IReviewQueryService
    {
        Task<Review?> Handle(GetReviewByIdQuery query);
        Task<IEnumerable<Review>> Handle(GetAllReviewsQuery query);
        Task<IEnumerable<Review>> Handle(GetReviewsByProductIdQuery query);
        Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userCustomerId);
    }
}
