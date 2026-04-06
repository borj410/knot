using System;

namespace KnotBackend.forums.Domain.Model.Aggregates
{
    public class UserForum
    {
        public int UserCustomerId { get; private set; } 

        public int ForumId { get; private set; } 

        public DateTime JoinedDate { get; private set; }

        private UserForum() { }

        public UserForum(int userCustomerId, int forumId)
        {
            UserCustomerId = userCustomerId;
            ForumId = forumId;
            JoinedDate = DateTime.UtcNow; 
        }
    }
}
