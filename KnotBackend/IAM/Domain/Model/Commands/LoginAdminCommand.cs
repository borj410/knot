using MediatR;
using KnotBackend.IAM.Application.Resources;

namespace KnotBackend.IAM.Domain.Model.Commands
{
    public record LoginAdminCommand(
        string Username,
        string Password,
        string SecurityPin
    ) : IRequest<LoginResponse>;
}