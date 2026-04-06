using System;
using System.Collections.Generic;

namespace KnotBackend.users.Domain.Model.Aggregates
{
    public class UserAdmin : User
    {
        public bool AdminAccess { get; private set; }

        public string SecurityPin { get; private set; }

        public decimal Capital { get; private set; }

        protected UserAdmin() : base()
        {
            Capital = 5000m; 
            SecurityPin = string.Empty;
        }

        public UserAdmin(string display, string username, string email, bool adminAccess, string securityPin)
            : base(display, username, email)
        {
            AdminAccess = adminAccess;
            SecurityPin = securityPin;
            Capital = 5000m; 
        }

        public UserAdmin(int id, string display, string username, string email, bool adminAccess, string securityPin)
            : base(id, display, username, email)
        {
            AdminAccess = adminAccess;
            SecurityPin = securityPin;
            Capital = 5000m;
        }

        public void Update(string display, string email, bool adminAccess, string securityPin)
        {
            base.UpdateUserProperties(display, email);
            AdminAccess = adminAccess;
            SecurityPin = securityPin;
        }

        public void AddCapital(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to add to capital must be positive.");
            }
            Capital += amount;
        }

        public void DecreaseCapital(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to decrease capital must be positive.");
            }
            if (Capital - amount < 0)
            {
                throw new InvalidOperationException("Capital cannot go below zero.");
            }
            Capital -= amount;
        }

        public void UpdateCapital(decimal newCapital)
        {
            if (newCapital < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newCapital), "Capital cannot be negative.");
            }
            Capital = newCapital;
        }
    }
}
