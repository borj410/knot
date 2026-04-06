using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KnotBackend.IAM.Application.Resources;
using KnotBackend.IAM.Domain.Model.Commands;
using KnotBackend.IAM.Domain.Repositories;
using KnotBackend.IAM.Application.Internal.OutboundServices;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.IAM.Application.Internal.CommandServices
{
    public class LoginAdminCommandHandler : IRequestHandler<LoginAdminCommand, LoginResponse>
    {
        private readonly IIdentityRepository _identityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IUserAdminContextFacade _userAdminContextFacade;

        public LoginAdminCommandHandler(
            IIdentityRepository identityRepository,
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IUserAdminContextFacade userAdminContextFacade)
        {
            _identityRepository = identityRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _userAdminContextFacade = userAdminContextFacade;
        }

        public async Task<LoginResponse> Handle(LoginAdminCommand command, CancellationToken cancellationToken)
        {
            var identity = await _identityRepository.GetByUsernameAsync(command.Username);
            
            if (identity == null || !identity.VerifyPassword(command.Password))
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid username or password.");
            }
            
            var userAdminExists = await _userAdminContextFacade.ExistsUserAdminById(identity.UserId);
            if (!userAdminExists)
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid username or password for admin login.");
            }
            
            var validPin = await _userAdminContextFacade.ValidateAdminSecurityPin(identity.UserId, command.SecurityPin);
            if (!validPin)
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid security pin.");
            }
            
            await _identityRepository.UpdateAsync(identity);
            await _unitOfWork.CompleteAsync();
            
            var roles = new List<string> { "Admin" };
            string token = _tokenService.GenerateToken(identity, roles);

            return new LoginResponse(identity.Id, identity.UserId, identity.UserName, true, "Login successful.", token);
        }
    }
}