using KnotBackend.notifications.Domain.Model.ValueObjects;

namespace KnotBackend.notifications.Domain.Model.Aggregates
{
    public class Notification
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public ENotificationType Type { get; private set; }
        public string Title { get; private set; }
        public string Content { get; private set; }
        public bool IsRead { get; private set; }
        public bool IsHidden { get; private set; }

        protected Notification()
        {
            Title = string.Empty;
            Content = string.Empty;
        }

        public Notification(int userId, ENotificationType type, DateTime createdAt, string? customTitle = null, string? customContent = null)
        {
            UserId = userId;
            CreatedAt = createdAt;
            Type = type;
            IsRead = false;
            IsHidden = false;
            SetTitleAndContentByType(type, customTitle, customContent);
        }

        public void MarkAsRead()
        {
            IsRead = true;
        }

        public void Hide()
        {
            IsHidden = true;
        }

        public void Unhide()
        {
            IsHidden = false;
        }

        private void SetTitleAndContentByType(ENotificationType type, string? customTitle, string? customContent)
        {
            if (!string.IsNullOrWhiteSpace(customTitle) || !string.IsNullOrWhiteSpace(customContent))
            {
                Title = string.IsNullOrWhiteSpace(customTitle) ? "Notification" : customTitle;
                Content = string.IsNullOrWhiteSpace(customContent) ? "An event just occurred." : customContent;
                return;
            }

            switch (type)
            {
                case ENotificationType.Welcome:
                    Title = "Welcome to Knot!";
                    Content = "We are thrilled to have you here.";
                    break;
                case ENotificationType.SellerPlan:
                    Title = "Welcome to the Seller plan";
                    Content = "Your account now has seller capabilities. Start publishing products.";
                    break;
                case ENotificationType.ProductSold:
                    Title = "Product sold";
                    Content = "Your product has been sold.";
                    break;
                case ENotificationType.ProductOutOfStock:
                    Title = "Product out of stock";
                    Content = "One of your products has run out of stock.";
                    break;
                case ENotificationType.OrderStatus:
                    Title = "Order status updated";
                    Content = "Your order status has changed.";
                    break;
                case ENotificationType.Login:
                    Title = "Welcome back";
                    Content = "Nice to see you again.";
                    break;
                case ENotificationType.Order:
                    Title = "Order received";
                    Content = "Your order is being processed.";
                    break;
                case ENotificationType.Plan:
                    Title = "Subscription updated";
                    Content = "Your plan has changed successfully.";
                    break;
                case ENotificationType.Like:
                    Title = "New activity";
                    Content = "One of your posts received new likes.";
                    break;
                default:
                    Title = "Notification";
                    Content = "An event just occurred.";
                    break;
            }
        }
    }
}
