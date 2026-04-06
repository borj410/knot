using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Model.Queries;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;

namespace KnotBackend.commerce.Application.Internal.QueryServices
{
    public class ReviewQueryService : IReviewQueryService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewQueryService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<Review?> Handle(GetReviewByIdQuery query)
        {
            return await _reviewRepository.GetByIdAsync(query.ReviewId);
        }

        public async Task<IEnumerable<Review>> Handle(GetAllReviewsQuery query)
        {
            return await _reviewRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Review>> Handle(GetReviewsByProductIdQuery query)
        {
            return await _reviewRepository.GetByProductIdAsync(query.ProductId);
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserIdAsync(int userCustomerId)
        {
            return await _reviewRepository.GetReviewsByUserIdAsync(userCustomerId);
        }
    }
}
