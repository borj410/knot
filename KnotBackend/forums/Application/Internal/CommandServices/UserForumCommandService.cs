using KnotBackend.shared.Domain.Repositories; 
using System;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.forums.Application.Internal.CommandServices
{
    public class UserForumCommandService : IUserForumCommandService
    {
        private readonly IForumRepository _forumRepository;
        private readonly IUserForumRepository _userForumRepository; 
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;

        public UserForumCommandService(
            IForumRepository forumRepository,
            IUserForumRepository userForumRepository,
            IUnitOfWork unitOfWork,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade
            )
        {
            _forumRepository = forumRepository;
            _userForumRepository = userForumRepository;
            _unitOfWork = unitOfWork;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
        }

        public async Task<UserForum> Handle(JoinForumCommand command)
        {
            var forum = await _forumRepository.GetByIdAsync(command.ForumId);
            if (forum == null)
            {
                throw new ApplicationException($"Forum with ID {command.ForumId} not found.");
            }

            var existsAsCustomer = await _userCustomerContextFacade.ExistsUserCustomerById(command.UserCustomerId);
            var existsAsAdmin = existsAsCustomer
                ? false
                : await _userAdminContextFacade.ExistsUserAdminById(command.UserCustomerId);

            if (!existsAsCustomer && !existsAsAdmin)
            {
                throw new ApplicationException($"User with ID {command.UserCustomerId} not found.");
            }
            
            var existingMembership = await _userForumRepository.GetByUserAndForumIdsAsync(command.UserCustomerId, command.ForumId);
            if (existingMembership != null)
            {
                throw new ApplicationException($"UserCustomer {command.UserCustomerId} is already a member of Forum {command.ForumId}.");
            }
            
            var userForum = new UserForum(command.UserCustomerId, command.ForumId);
            
            await _userForumRepository.AddAsync(userForum); 
            
            await _unitOfWork.CompleteAsync();

            return userForum;
        }

        public async Task<bool> Handle(LeaveForumCommand command) 
        {
            var userForum = await _userForumRepository.GetByUserAndForumIdsAsync(command.UserCustomerId, command.ForumId);

            if (userForum == null)
            {
                return false; 
            }

            await _userForumRepository.DeleteAsync(userForum); 
            await _unitOfWork.CompleteAsync(); 
            return true;
        }
    }
}
