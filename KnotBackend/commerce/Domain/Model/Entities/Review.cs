using KnotBackend.commerce.Domain.Model.Aggregates; 

namespace KnotBackend.commerce.Domain.Model.Entities
{
    public class Review
    {
        public int Id { get; private set; }

        public string Content { get; private set; }

        public int Stars { get; private set; }

        public int ProductId { get; private set; }
        
        public int UserCustomerId { get; private set; } 

        protected Review() { }
        
        public Review(int productId, int userCustomerId, string content, int stars)
        {
            ProductId = productId;
            UserCustomerId = userCustomerId;
            Content = content;
            Stars = stars;
        }
        
        public void Update(string newContent, int newStars)
        {
            if (string.IsNullOrWhiteSpace(newContent)) 
                throw new ArgumentException("Content cannot be empty or whitespace.", nameof(newContent));
            if (newStars < 1 || newStars > 5) 
                throw new ArgumentOutOfRangeException(nameof(newStars), "Stars must be between 1 and 5.");

            Content = newContent;
            Stars = newStars;
        }
        
        /* public void Anonymize()
        {
            UserCustomerId = UserConstants.DeletedUserId;
        } */
    }
}
