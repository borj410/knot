namespace KnotBackend.users.Domain.Model.Commands
{
    public record UpdateUserAdminCommand(
        int UserAdminId,
        string Display,
        string Username,
        string Email,
        bool AdminAccess,
        string SecurityPin
    );
}
