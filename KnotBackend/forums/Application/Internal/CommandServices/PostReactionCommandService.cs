using KnotBackend.shared.Domain.Repositories;
using System.Threading.Tasks;
using System;
using KnotBackend.forums.Domain.Model.Aggregates;
using KnotBackend.forums.Domain.Model.Commands;
using KnotBackend.forums.Domain.Model.ValueObjects;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;

namespace KnotBackend.forums.Application.Internal.CommandServices
{
    public class PostReactionCommandService : IPostReactionCommandService
    {
        private readonly IPostReactionRepository _postReactionRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PostReactionCommandService(
            IPostReactionRepository postReactionRepository,
            IPostRepository postRepository,
            IUnitOfWork unitOfWork)
        {
            _postReactionRepository = postReactionRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PostReaction?> Handle(PostReactionCommand command)
        {
            bool postExists = await _postRepository.ExistsAsync(command.PostId);
            if (!postExists)
            {
                throw new ArgumentException($"Post with ID {command.PostId} not found. Cannot react.");
            }
            
            var existingReaction = await _postReactionRepository.GetByUserIdAndPostIdAsync(command.UserId, command.PostId);
            
            if (existingReaction != null)
            {
                // Existing reaction: delete or update.
                if (command.Type == ReactionType.None || command.Type == existingReaction.Type)
                {
                    // Remove reaction when type is None or unchanged.
                    await _postReactionRepository.DeleteAsync(existingReaction);
                    await _unitOfWork.CompleteAsync();
                    return null;
                }
                else
                {
                    // Switch reaction type.
                    existingReaction.UpdateReactionType(command.Type);
                    await _postReactionRepository.UpdateAsync(existingReaction);
                    await _unitOfWork.CompleteAsync();
                    return existingReaction;
                }
            }
            else
            {
                // No existing reaction: create if requested type is not None.
                if (command.Type == ReactionType.None)
                {
                    return null;
                }
                
                var newReaction = new PostReaction(command.UserId, command.PostId, command.Type);
                await _postReactionRepository.AddAsync(newReaction);
                await _unitOfWork.CompleteAsync();
                return newReaction;
            }
        }
    }
}
