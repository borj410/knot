using System;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Aggregates
{
    public class PostReaction
    {
        public int Id { get; private set; }

        public int UserId { get; private set; }

        public int PostId { get; private set; }

        public ReactionType Type { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        protected PostReaction() { }

        public PostReaction(int userId, int postId, ReactionType type)
        {
            if (type == ReactionType.None)
            {
                throw new ArgumentException("Cannot create a reaction with type None.", nameof(type));
            }

            UserId = userId;
            PostId = postId;
            Type = type;
            UpdatedAt = DateTime.UtcNow;
        }
        
        public void UpdateReactionType(ReactionType newType)
        {
            if (newType == ReactionType.None)
            {
                 throw new ArgumentException("Use deletion logic to remove a reaction, not the Update method.", nameof(newType));
            }
            if (Type != newType)
            {
                Type = newType;
                UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
