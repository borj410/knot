using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.commerce.Application.Internal.CommandServices
{
    public class ReviewCommandService : IReviewCommandService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IUnitOfWork _unitOfWork;

        public ReviewCommandService(
            IReviewRepository reviewRepository,
            IProductRepository productRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            IUnitOfWork unitOfWork)
        {
            _reviewRepository = reviewRepository;
            _productRepository = productRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _unitOfWork = unitOfWork;
        }

        public async Task<Review> Handle(CreateReviewCommand command)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId);
            if (product == null)
            {
                throw new ArgumentException($"Product with ID {command.ProductId} was not found.");
            }

            var userExists = await _userCustomerContextFacade.ExistsUserCustomerById(command.UserCustomerId);
            if (!userExists)
            {
                throw new ArgumentException($"UserCustomer with ID {command.UserCustomerId} was not found.");
            }

            var review = new Review(command.ProductId, command.UserCustomerId, command.Content, command.Stars);
            await _reviewRepository.AddAsync(review);
            await _unitOfWork.CompleteAsync();
            return review;
        }

        public async Task<Review> Handle(UpdateReviewCommand command)
        {
            var review = await _reviewRepository.GetByIdAsync(command.ReviewId);
            if (review == null)
            {
                throw new ArgumentException($"Review with ID {command.ReviewId} was not found.");
            }

            if (review.UserCustomerId != command.UserCustomerId)
            {
                throw new UnauthorizedAccessException("Only the owner can update the review.");
            }

            review.Update(command.Content, command.Stars);
            await _reviewRepository.UpdateAsync(review);
            await _unitOfWork.CompleteAsync();
            return review;
        }

        public async Task<bool> Handle(DeleteReviewCommand command)
        {
            var review = await _reviewRepository.GetByIdAsync(command.ReviewId);
            if (review == null)
            {
                return false;
            }

            var isAdmin = await _userAdminContextFacade.ExistsUserAdminById(command.UserCustomerId);
            if (review.UserCustomerId != command.UserCustomerId && !isAdmin)
            {
                throw new UnauthorizedAccessException("Only the owner can delete the review.");
            }

            await _reviewRepository.DeleteAsync(review);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
