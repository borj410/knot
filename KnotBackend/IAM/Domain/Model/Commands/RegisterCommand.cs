using MediatR;
namespace KnotBackend.IAM.Domain.Model.Commands
{
    public record RegisterCommand(
        int UserId,
        string Username,
        string Password
    ): IRequest<int>;
}