namespace KnotBackend.commerce.Domain.Model.Commands
{
    public record CreateReviewCommand(
        int ProductId,
        int UserCustomerId,
        string Content,
        int Stars
    );
}