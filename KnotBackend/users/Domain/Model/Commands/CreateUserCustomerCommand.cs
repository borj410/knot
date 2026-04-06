namespace KnotBackend.users.Domain.Model.Commands
{
    public record CreateUserCustomerCommand(
        string Display,
        string Username,
        string Email,
        string Icon,
        string Phrase
    );
}
