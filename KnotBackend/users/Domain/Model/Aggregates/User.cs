using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace KnotBackend.users.Domain.Model.Aggregates
{
    public abstract class User
    {
        public int Id { get; protected set; } 

        public string Display { get; private set; }

        public string Username { get; private set; }

        public string Email { get; private set; }

        protected User() { }

        public User(string display, string username, string email)
            : this(0, display, username, email, false)
        {
        }

        protected User(int id, string display, string username, string email, bool useManualId)
        {
            if (useManualId && id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Manual user ID must be greater than zero.");
            }

            if (useManualId)
            {
                Id = id;
            }

            Display = display;
            Username = username;
            Email = email;
        }

        protected User(int id, string display, string username, string email)
            : this(id, display, username, email, true)
        {
        }

        protected void UpdateUserProperties(string display, string email)
        {
            Display = display;
            Email = email;
        }
        
        public void UpdateUsername(string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername)) throw new ArgumentException("Username cannot be empty.");
            Username = newUsername; 
        }
    }
}
