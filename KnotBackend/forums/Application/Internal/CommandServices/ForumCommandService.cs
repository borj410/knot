using KnotBackend.shared.Domain.Repositories;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;
using KnotBackend.users.Interfaces.ACL;


namespace KnotBackend.forums.Application.Internal.CommandServices
{
    public class ForumCommandService : IForumCommandService
    {
        private readonly IForumRepository _forumRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserForumCommandService _userForumCommandService;
        private readonly IUserAdminContextFacade _userAdminContextFacade;

        public ForumCommandService(
            IForumRepository forumRepository,
            IUnitOfWork unitOfWork,
            IUserForumCommandService userForumCommandService,
            IUserAdminContextFacade userAdminContextFacade)
        {
            _forumRepository = forumRepository;
            _unitOfWork = unitOfWork;
            _userForumCommandService = userForumCommandService;
            _userAdminContextFacade = userAdminContextFacade;
        }
        
        public async Task<Forum> Handle(CreateForumCommand command)
        {
            var forum = new Forum(
                command.Name, 
                command.Description, 
                command.Type, 
                command.OwnerId,
                command.Image, 
                command.Banner
            );
            
            await _forumRepository.AddAsync(forum);
            
            await _unitOfWork.CompleteAsync();
            
            if (forum.Id == 0)
            {
                throw new ApplicationException("Forum could not be created or ID was not generated.");
            }
            
            var joinCommand = new JoinForumCommand(
                UserCustomerId: command.OwnerId,
                ForumId: forum.Id
            );
            
            var userForum = await _userForumCommandService.Handle(joinCommand);

            if (userForum == null)
            {
                throw new ApplicationException("Forum created, but owner could not be joined. Possible OwnerId invalid.");
            }
            
            return forum;
        }
        
        public async Task<Forum> Handle(UpdateForumCommand command)
        {
            var forum = await _forumRepository.GetByIdAsync(command.ForumId);
            
            if (forum == null)
            {
                throw new ArgumentException($"Forum with ID {command.ForumId} not found.");
            }

            if (forum.OwnerId != command.UserCustomerId)
            {
                throw new ApplicationException($"UserCustomer ID {command.UserCustomerId} is not the owner of Forum ID {command.ForumId} and cannot update it.");
            }
            
            forum.Update(
                command.Name, 
                command.Description, 
                command.Type, 
                command.Image, 
                command.Banner
            );

            await _forumRepository.UpdateAsync(forum);
            await _unitOfWork.CompleteAsync();

            return forum;
        }
        
        public async Task<bool> Handle(DeleteForumCommand command)
        {
            var forum = await _forumRepository.GetByIdAsync(command.ForumId);
            
            if (forum == null)
            {
                return false;
            }

            var isAdmin = await _userAdminContextFacade.ExistsUserAdminById(command.UserCustomerId);
            if (forum.OwnerId != command.UserCustomerId && !isAdmin)
            {
                throw new ApplicationException($"UserCustomer ID {command.UserCustomerId} is not the owner of Forum ID {command.ForumId} and cannot delete it.");
            }

            await _forumRepository.DeleteAsync(forum);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
