using System;
using KnotBackend.shared.Domain.Constants;

namespace KnotBackend.forums.Domain.Model.Aggregates
{
    public class Comment
    {
        public int Id { get; private set; }

        public int PostId { get; private set; } 

        public int UserId { get; private set; }      

        public string Username { get; private set; }

        public string Content { get; private set; }

        public DateTime CreatedAt { get; private set; } 

        protected Comment() { }

        public Comment(int postId, int userId, string username, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Comment content cannot be empty.", nameof(content));
            }

            PostId = postId;
            UserId = userId;
            Username = username;
            Content = content;
            CreatedAt = DateTime.UtcNow; 
        }
        
        public void Update(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException("Comment content cannot be empty.", nameof(content));
            }
            Content = content;
        }
        
        public void Anonymize()
        {
            UserId = UserConstants.DeletedUserId;
            Username = UserConstants.DeletedUsername;
        }
    }
}
