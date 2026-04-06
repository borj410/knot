using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KnotBackend.IAM.Domain.Model.Commands;
using KnotBackend.IAM.Domain.Model.Aggregates;
using KnotBackend.IAM.Domain.Repositories;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.IAM.Application.Internal.CommandServices
{
    public class UpdateIdentitySecurityCommandHandler : IRequestHandler<UpdateIdentitySecurityCommand, bool>
    {
        private readonly IIdentityRepository _identityRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IUnitOfWork _unitOfWork;
        
        public UpdateIdentitySecurityCommandHandler(
            IIdentityRepository identityRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            IUnitOfWork unitOfWork
        )
        {
            _identityRepository = identityRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _unitOfWork = unitOfWork;
        }
        
        public async Task<bool> Handle(UpdateIdentitySecurityCommand request, CancellationToken cancellationToken)
        {
            var identity = await _identityRepository.GetByUserIdAsync(request.UserId);
            var isCustomer = await _userCustomerContextFacade.ExistsUserCustomerById(request.UserId);
            var isAdmin = !isCustomer && await _userAdminContextFacade.ExistsUserAdminById(request.UserId);

            if (identity == null || (!isCustomer && !isAdmin)) return false;

            if (!identity.HashedPassword.Matches(request.CurrentPassword))
                throw new ArgumentException("Invalid current password.");
            
            if (!string.IsNullOrEmpty(request.NewUsername))
            {
                var exists = await _identityRepository.ExistsByUsernameAsync(request.NewUsername);
                if (exists) throw new ArgumentException("Username already taken.");

                identity.UpdateUsername(request.NewUsername);
                var updated = isCustomer
                    ? await _userCustomerContextFacade.UpdateUsername(request.UserId, request.NewUsername)
                    : await _userAdminContextFacade.UpdateUsername(request.UserId, request.NewUsername);
                if (!updated) return false;
            }
            
            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                identity.UpdatePassword(request.CurrentPassword, request.NewPassword);
            }

            await _identityRepository.UpdateAsync(identity);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}