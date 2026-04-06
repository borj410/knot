namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record UpdateReviewCommand(
        int ReviewId,
        int UserCustomerId,
        string Content,
        int Stars
    );
}