using MediatR;
using KnotBackend.IAM.Application.Resources;

namespace KnotBackend.IAM.Domain.Model.Commands
{
    public record LoginCommand(
        string Username,
        string Password
    ): IRequest<LoginResponse>;
}