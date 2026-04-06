using System;
using KnotBackend.shared.Domain.Constants;

namespace KnotBackend.forums.Domain.Model.Aggregates
{
    public class Post
    {
        public int Id { get; private set; }

        public int ForumId { get; private set; } 

        public int UserId { get; private set; }      

        public string Username { get; private set; }

        public string Content { get; private set; }

        public string Img { get; private set; }

        public DateTime CreatedAt { get; private set; } 

        public Forum Forum { get; private set; }

        protected Post() { }

        public Post(int forumId, int userId, string username, string content, string img)
        {
            ForumId = forumId;
            UserId = userId;
            Username = username;
            Content = content;
            Img = img;
            CreatedAt = DateTime.UtcNow; 
        }

        public void Update(string content, string img)
        {
            Content = content;
            Img = img;
        }
        
        public void Anonymize()
        {
            UserId = UserConstants.DeletedUserId;
            Username = UserConstants.DeletedUsername;
        }
    }
}
