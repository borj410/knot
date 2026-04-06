namespace KnotBackend.users.Domain.Model.Commands
{
    public record UpdateUserCustomerCommand(
        int UserCustomerId,
        string Display,
        string Email,
        string Icon,
        string Phrase);
}
