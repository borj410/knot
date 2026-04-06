using System.Collections.Generic;
using System.Linq;
using KnotBackend.forums.Domain.Model.ValueObjects;

namespace KnotBackend.forums.Domain.Model.Aggregates
{
    public class Forum
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public int OwnerId { get; private set; }     
        
        public ForumType Type { get; private set; } 

        public string Image { get; private set; }

        public string Banner { get; private set; }


        public ICollection<UserForum> UserForums { get; private set; } = new List<UserForum>();

        private Forum()
        {
            UserForums = new List<UserForum>();
            Name = string.Empty;
            Description = string.Empty;
            Image = string.Empty;
            Banner = string.Empty;
            OwnerId = 0;
        }

        public Forum(string name, string description, ForumType type, int ownerId, string? image = null, string? banner = null) 
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));
            if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty.", nameof(description));

            Name = name;
            Description = description;
            Type = type;
            OwnerId = ownerId;
            Image = image ?? string.Empty; 
            Banner = banner ?? string.Empty;
            UserForums = new List<UserForum>();
        }

        
        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name cannot be empty.", nameof(newName));
            Name = newName;
        }

        public void UpdateDescription(string newDescription)
        {
            if (string.IsNullOrWhiteSpace(newDescription)) throw new ArgumentException("Description cannot be empty.", nameof(newDescription));
            Description = newDescription;
        }

        public void UpdateType(ForumType newType) 
        {
            Type = newType;
        }

        public void UpdateImage(string? newImage)
        {
            Image = newImage ?? string.Empty;
        }

        public void UpdateBanner(string? newBanner)
        {
            Banner = newBanner ?? string.Empty;
        }

        public void Update(string newName, string newDescription, ForumType newType, string newImage, string newBanner)
        {
            UpdateName(newName);
            UpdateDescription(newDescription);
            UpdateType(newType);
            UpdateImage(newImage);
            UpdateBanner(newBanner);
        }

        public void AddUser(int userCustomerId)
        {
            if (UserForums.Any(uc => uc.UserCustomerId == userCustomerId))
            {
                return;
            }
            UserForums.Add(new UserForum(userCustomerId, this.Id));
        }
        
        public void AnonymizeOwner(int deletedUserId)
        {
            // Caller provides the deleted-user ID used for anonymization.
            OwnerId = deletedUserId;
        }
    }
}
