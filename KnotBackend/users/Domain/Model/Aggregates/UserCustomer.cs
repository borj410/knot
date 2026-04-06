using System.Collections.Generic;
using System;
using KnotBackend.users.Domain.Model.ValueObjects;

namespace KnotBackend.users.Domain.Model.Aggregates
{
    public class UserCustomer : User
    {
        public string Icon { get; private set; }

        public string Phrase { get; private set; }

        public SubscriptionPlan Subscription { get; private set; }

        /// <summary>
        /// Available balance for this customer account.
        /// </summary>
        public decimal Capital { get; private set; }


        protected UserCustomer() : base()
        {
            Icon = string.Empty;
            Phrase = string.Empty;
            Capital = 0m;
        }

        public UserCustomer(string display, string username, string email, string icon, string phrase, SubscriptionPlan subscription, decimal capital = 0m)
            : base(display, username, email)
        {
            Icon = icon;
            Phrase = phrase;
            Subscription = subscription;
            Capital = capital;
        }

        public UserCustomer(int id, string display, string username, string email, string icon, string phrase, SubscriptionPlan subscription, decimal capital = 0m)
            : base(id, display, username, email)
        {
            Icon = icon;
            Phrase = phrase;
            Subscription = subscription;
            Capital = capital;
        }

        public void Update(string display, string email, string icon, string phrase)
        {
            base.UpdateUserProperties(display, email);
            Icon = icon;
            Phrase = phrase;
        }

        public void UpdateSubscription(SubscriptionPlan newSubscriptionPlan)
        {
            Subscription = newSubscriptionPlan;
        }

        /// <summary>
        /// Adds a positive amount to the customer capital.
        /// </summary>
        public void AddCapital(decimal amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount to add to capital must be positive.");
            }

            Capital += amount;
        }

        /// <summary>
        /// Decreases customer capital by a positive amount.
        /// </summary>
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

        /// <summary>
        /// Replaces customer capital with a non-negative amount.
        /// </summary>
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
