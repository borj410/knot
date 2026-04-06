using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Interfaces.ACL;
using System;
using System.Threading.Tasks;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.Queries;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;

namespace KnotBackend.forums.Application.Internal.CommandServices
{
    public class CommentCommandService : ICommentCommandService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUserCustomerContextFacade _userCustomerContextFacade;
        private readonly IUserAdminContextFacade _userAdminContextFacade;
        private readonly IForumQueryService _forumQueryService;
        private readonly IUnitOfWork _unitOfWork;

        public CommentCommandService(
            ICommentRepository commentRepository,
            IPostRepository postRepository,
            IUserCustomerContextFacade userCustomerContextFacade,
            IUserAdminContextFacade userAdminContextFacade,
            IForumQueryService forumQueryService,
            IUnitOfWork unitOfWork)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _userCustomerContextFacade = userCustomerContextFacade;
            _userAdminContextFacade = userAdminContextFacade;
            _forumQueryService = forumQueryService;
            _unitOfWork = unitOfWork;
        }
        
        public async Task<Comment> Handle(CreateCommentCommand command)
        {
            bool postExists = await _postRepository.ExistsAsync(command.PostId);
            if (!postExists)
            {
                throw new ArgumentException($"Post with ID {command.PostId} not found.");
            }
            
            var customerProfile = await _userCustomerContextFacade.GetUserCustomerProfileById(command.UserId);
            var adminProfile = customerProfile == null
                ? await _userAdminContextFacade.GetUserAdminProfileById(command.UserId)
                : null;

            var username = customerProfile?.Username ?? adminProfile?.Username;
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException($"User with ID {command.UserId} not found.");
            }

            var newComment = new Comment(
                command.PostId,
                command.UserId,
                username,
                command.Content
            );

            await _commentRepository.AddAsync(newComment);
            await _unitOfWork.CompleteAsync();
            return newComment;
        }
        
        public async Task<bool> Handle(DeleteCommentCommand command)
        {
            var commentDetails = await _commentRepository.GetPostAndAuthorIdsByIdAsync(command.CommentId);

            if (commentDetails == null)
            {
                return false;
            }

            var (postId, authorUserId) = commentDetails.Value;
            
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null)
            {
                throw new InvalidOperationException($"Post ID {postId} associated with comment {command.CommentId} not found.");
            }
            int forumId = post.ForumId;

            
            bool isAuthor = authorUserId == command.UserId;
            bool isForumOwner = await _forumQueryService.Handle(new CheckUserOwnerQuery(command.UserId, forumId));
            bool isAdmin = await _userAdminContextFacade.ExistsUserAdminById(command.UserId);

            if (!isAuthor && !isForumOwner && !isAdmin)
            {
                throw new ApplicationException($"User ID {command.UserId} is neither the author of Comment ID {command.CommentId} nor the owner of Forum ID {forumId} and cannot delete it.");
            }
            
            var commentToDelete = await _commentRepository.GetByIdAsync(command.CommentId);
            await _commentRepository.DeleteAsync(commentToDelete);
            await _unitOfWork.CompleteAsync();

            return true;
        }
    }
}