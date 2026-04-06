using KnotBackend.users.Domain.Model.Aggregates;
using MediatR;

namespace KnotBackend.users.Domain.Model.Commands
{
    public record RegisterUserCustomerCompositeCommand(
        string Username,
        string Password,
        string Display,
        string Email,
        string? Icon,
        string? Phrase
    ) : IRequest<UserCustomer>;
}