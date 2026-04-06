using KnotBackend.shared.Domain.Repositories; 
using System.Threading.Tasks;
using KnotBackend.users.Interfaces.ACL;
using System;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;

namespace KnotBackend.forums.Application.Internal.CommandServices
{
    public class PostCommandService : IPostCommandService
    {
        private readonly IPostRepository _postRepository;
        private readonly IForumRepository _forumRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IForumQueryService _forumQueryService;
        private readonly IPostQueryService _postQueryService;

        public PostCommandService(
            IPostRepository postRepository,
            IForumRepository forumRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            IUnitOfWork unitOfWork,
            IForumQueryService forumQueryService,
            IPostQueryService postQueryService)
        {
            _postRepository = postRepository;
            _forumRepository = forumRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _unitOfWork = unitOfWork;
            _forumQueryService = forumQueryService;
            _postQueryService = postQueryService;
        }

        public async Task<Post> Handle(CreatePostCommand command)
        {
            var forum = await _forumRepository.GetByIdAsync(command.ForumId);
            if (forum == null)
            {
                throw new ArgumentException($"Forum with ID {command.ForumId} not found.");
            }
            
            var customerProfile = await _userCustomerContextFacade.GetUserCustomerProfileById(command.UserId);
            var adminProfile = customerProfile == null
                ? await _userAdminContextFacade.GetUserAdminProfileById(command.UserId)
                : null;

            var username = customerProfile?.Username ?? adminProfile?.Username;
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException($"User with ID '{command.UserId}' not found.");
            }
            
            var post = new Post(
                command.ForumId, 
                command.UserId,
                username,
                command.Content, 
                command.Img
            );
            
            await _postRepository.AddAsync(post);
            
            await _unitOfWork.CompleteAsync(); 

            return post;
        }
        
        public async Task<Post> Handle(UpdatePostCommand command)
        {
            // 1. Obtener el post
            var post = await _postRepository.GetByIdAsync(command.PostId);
            
            if (post == null)
            {
                throw new ArgumentException($"Post with ID {command.PostId} not found.");
            }
            
            bool isAuthor = await _postQueryService.Handle(new CheckPostAuthorQuery(command.PostId, command.UserId));
            
            if (!isAuthor)
            {
                throw new ApplicationException($"User ID {command.UserId} is not the author of Post ID {command.PostId} and cannot edit it.");
            }

            // 3. Actualizar y Persistir
            post.Update(command.Content, command.Img);
            
            await _postRepository.UpdateAsync(post);
            await _unitOfWork.CompleteAsync();

            return post;
        }
        
        public async Task<bool> Handle(DeletePostCommand command)
        {
            // 1. Obtener el post
            var post = await _postRepository.GetByIdAsync(command.PostId);
            
            if (post == null)
            {
                return false; // El post ya no existe
            }
            
            bool isAuthor = post.UserId == command.UserId;
            bool isForumOwner = await _forumQueryService.Handle(new CheckUserOwnerQuery(command.UserId, post.ForumId));
            bool isAdmin = await _userAdminContextFacade.ExistsUserAdminById(command.UserId);
            
            if (!isAuthor && !isForumOwner && !isAdmin)
            {
                throw new ApplicationException($"User ID {command.UserId} is neither the author of Post ID {command.PostId} nor the owner of Forum ID {post.ForumId} and cannot delete it.");
            }

            // 3. Eliminar y Persistir
            await _postRepository.DeleteAsync(post);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}
