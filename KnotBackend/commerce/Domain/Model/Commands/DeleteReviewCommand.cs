namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record DeleteReviewCommand(int ReviewId, int UserCustomerId);
}