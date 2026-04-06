namespace KnotBackend.users.Domain.Model.Commands
{
    public record DeleteUserCustomerCommand(
        int UserCustomerId
    );
}
