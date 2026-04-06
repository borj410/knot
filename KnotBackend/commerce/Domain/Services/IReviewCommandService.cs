using KnotBackend.commerce.Domain.Model.Commands;
using KnotBackend.commerce.Domain.Model.Entities;

namespace KnotBackend.commerce.Domain.Services
{
    public interface IReviewCommandService
    {
        Task<Review> Handle(CreateReviewCommand command);
        Task<Review> Handle(UpdateReviewCommand command);
        Task<bool> Handle(DeleteReviewCommand command);
    }
}
