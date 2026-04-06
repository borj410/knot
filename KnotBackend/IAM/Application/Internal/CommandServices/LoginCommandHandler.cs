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
using KnotBackend.shared.Domain.Constants;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.IAM.Application.Internal.CommandServices
{
    public class LoginCustomerCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IIdentityRepository _identityRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;

        public LoginCustomerCommandHandler(
            IIdentityRepository identityRepository,
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IUserCustomerContextFacade userCustomerContextFacade)
        {
            _identityRepository = identityRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _userCustomerContextFacade = userCustomerContextFacade;
        }

        public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var identity = await _identityRepository.GetByUsernameAsync(command.Username);

            
            if (identity == null || !identity.VerifyPassword(command.Password))
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid username or password.");
            }

            if (identity.UserId == UserConstants.DeletedUserId)
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid username or password.");
            }
            
            
            var userExists = await _userCustomerContextFacade.ExistsUserCustomerById(identity.UserId);
            if (!userExists)
            {
                return new LoginResponse(0, 0, command.Username, false, "Invalid username or password for customer login.");
            }
            
            await _identityRepository.UpdateAsync(identity);
            await _unitOfWork.CompleteAsync();
            
            var roles = new List<string> { "UserCustomer" };
            string token = _tokenService.GenerateToken(identity, roles);

            return new LoginResponse(identity.Id, identity.UserId, identity.UserName, true, "Login successful.", token);
        }
    }
}