namespace KnotBackend.users.Domain.Model.Commands
{
    public record UpdateUserCustomerSubscriptionCommand(
        int UserCustomerId,
        string NewSubscriptionPlan
    );
}
