using KnotBackend.shared.Domain.Repositories;
using System;
using System.Threading.Tasks;
using System.Linq;
using KnotBackend.shared.Domain.Constants;
using KnotBackend.commerce.Interfaces.ACL;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.IAM.Domain.Repositories;
using KnotBackend.users.Domain.Model.ValueObjects;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Model.ValueObjects;
using KnotBackend.notifications.Domain.Services;


namespace KnotBackend.users.Application.Internal.CommandServices
{
    /// <summary>
    /// Command service implementation for <see cref="UserCustomer"/> operations.
    /// </summary>
    public class UserCustomerCommandService : IUserCustomerCommandService
    {
        private readonly IUserCustomerRepository _userCustomerRepository;
        // private readonly IProductRepository _productRepository; 
        private readonly IUnitOfWork _unitOfWork;
        // private readonly INotificationCommandService _notificationCommandService;
        // private readonly IPostRepository _postRepository;
        // private readonly ICommentRepository _commentRepository;
        // private readonly IReviewRepository _reviewRepository;
        private readonly IIdentityRepository _identityRepository;
        // private readonly IForumRepository _forumRepository;
        private readonly IUserAdminRepository _userAdminRepository;
        private readonly IProductContextFacade _productContextFacade;
        private readonly INotificationCommandService _notificationCommandService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCustomerCommandService"/> class.
        /// </summary>
        public UserCustomerCommandService(
            IUserCustomerRepository userCustomerRepository,
            // IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            // INotificationCommandService notificationCommandService,
            // IPostRepository postRepository,
            // ICommentRepository commentRepository,
            // IReviewRepository reviewRepository,
            IIdentityRepository identityRepository,
            // IForumRepository forumRepository,
            IUserAdminRepository userAdminRepository,
            IProductContextFacade productContextFacade,
            INotificationCommandService notificationCommandService)
             
        {
            _userCustomerRepository = userCustomerRepository;
            // _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            // _notificationCommandService = notificationCommandService;
            // _postRepository = postRepository;
            // _commentRepository = commentRepository;
            // _reviewRepository = reviewRepository;
            _identityRepository = identityRepository;
            // _forumRepository = forumRepository;
            _userAdminRepository = userAdminRepository;
            _productContextFacade = productContextFacade;
            _notificationCommandService = notificationCommandService;
        }

        /// <summary>
        /// Creates a user customer after username and email uniqueness checks.
        /// </summary>
        public async Task<UserCustomer> Handle(CreateUserCustomerCommand command)
        {
            
            if (await _userCustomerRepository.ExistsByUsernameAsync(command.Username))
            {
                throw new ArgumentException($"User with username '{command.Username}' already exists.");
            }
            
            if (await _userCustomerRepository.ExistsByEmailAsync(command.Email))
            {
                throw new ArgumentException($"User with email '{command.Email}' already exists.");
            }
            
            var userCustomer = new UserCustomer(
                command.Display,
                command.Username,
                command.Email,
                command.Icon, 
                command.Phrase, 
                SubscriptionPlan.basic
            );
            
            await _userCustomerRepository.AddAsync(userCustomer);
            await _unitOfWork.CompleteAsync();

            
            /* await _notificationCommandService.Handle(new CreateNotificationCommand(
                userCustomer.Id,           
                ENotificationType.Welcome, 
                DateTime.UtcNow          
            )); */

            return userCustomer;
        }

        /// <summary>
        /// Updates an existing user customer.
        /// </summary>
        public async Task<UserCustomer> Handle(UpdateUserCustomerCommand command)
        {
            var userCustomer = await _userCustomerRepository.GetByIdAsync(command.UserCustomerId);
            if (userCustomer == null)
            {
                throw new ArgumentException($"UserCustomer with ID {command.UserCustomerId} not found.");
            }
            
            var oldSubscription = userCustomer.Subscription;
            
            userCustomer.Update(
                command.Display,
                command.Email,
                command.Icon,
                command.Phrase
                );

            
            await _userCustomerRepository.UpdateAsync(userCustomer);
            await _unitOfWork.CompleteAsync();
            
            /* if (oldSubscription != SubscriptionPlan.seller && userCustomer.Subscription == SubscriptionPlan.seller)
            {
                await _notificationCommandService.Handle(new CreateNotificationCommand(
                    userCustomer.Id,       
                    ENotificationType.Plan, 
                    DateTime.UtcNow
                ));
            } */

            return userCustomer;
        }

        /// <summary>
        /// Deletes a user customer and related identity data.
        /// </summary>
        public async Task<bool> Handle(DeleteUserCustomerCommand command)
        {
            
            var userCustomer = await _userCustomerRepository.GetByIdAsync(command.UserCustomerId);
            if (userCustomer == null)
            {
                return false; 
            }

            await _productContextFacade.ForceDeactivateBySellerIdAsync(
                command.UserCustomerId,
                UserConstants.DeletedUserId);
            
            // Anonimizar Posts
            /* var posts = await _postRepository.GetPostsByUserIdAsync(command.UserCustomerId);
            foreach (var post in posts)
            {
                post.Anonymize();
                await _postRepository.UpdateAsync(post);
            } */

            // Anonimizar Comentarios
            /* var comments = await _commentRepository.GetCommentsByUserIdAsync(command.UserCustomerId); 
            foreach (var comment in comments)
            {
                comment.Anonymize();
                await _commentRepository.UpdateAsync(comment);
            } */
    
            // Anonymize reviews
            /* var reviews = await _reviewRepository.GetReviewsByUserIdAsync(command.UserCustomerId);
            foreach (var review in reviews)
            {
                review.Anonymize();
                await _reviewRepository.UpdateAsync(review);
            } */
            
            /* var forums = await _forumRepository.GetForumsByOwnerIdAsync(command.UserCustomerId);
            foreach (var forum in forums)
            {
                forum.AnonymizeOwner(UserConstants.DeletedUserId);
                await _forumRepository.UpdateAsync(forum);
            } */
            
            var identity = await _identityRepository.GetByUserIdAsync(command.UserCustomerId);
            if (identity != null)
            {
                await _identityRepository.DeleteAsync(identity);
            }
            
            await _userCustomerRepository.DeleteAsync(userCustomer);
            await _unitOfWork.CompleteAsync();
            return true;
        }
        
        /// <summary>
        /// Updates a user customer's subscription plan.
        /// </summary>
        public async Task<UserCustomer> Handle(UpdateUserCustomerSubscriptionCommand command)
        {
            
            var userCustomer = await _userCustomerRepository.GetByIdAsync(command.UserCustomerId);
            if (userCustomer == null)
            {
                throw new ArgumentException($"UserCustomer with ID {command.UserCustomerId} not found.");
            }

            var oldSubscription = userCustomer.Subscription;
            
            if (string.IsNullOrWhiteSpace(command.NewSubscriptionPlan))
            {
                throw new ArgumentException("Subscription plan cannot be empty.", nameof(command.NewSubscriptionPlan));
            }
            
            if (!Enum.TryParse<SubscriptionPlan>(command.NewSubscriptionPlan, true, out var plan))
            {
                throw new ArgumentException($"Invalid subscription plan: '{command.NewSubscriptionPlan}'. Allowed values are 'basic' or 'seller'.");
            }
            
            userCustomer.UpdateSubscription(plan);

            await _userCustomerRepository.UpdateAsync(userCustomer);
            await _unitOfWork.CompleteAsync();
            
            if (oldSubscription != SubscriptionPlan.seller && userCustomer.Subscription == SubscriptionPlan.seller)
            {
                await _notificationCommandService.Handle(new CreateNotificationCommand(
                    userCustomer.Id,       
                    ENotificationType.SellerPlan,
                    DateTime.UtcNow,
                    "Welcome to the Seller plan",
                    "Your subscription has been upgraded. You can now publish products as a seller."
                ));
                
                var userAdmins = await _userAdminRepository.GetAllAsync();
                var admin = userAdmins.FirstOrDefault();

                // add admin capital
                if (admin != null)
                {
                    admin.AddCapital(40);
                    await _userAdminRepository.UpdateAsync(admin);
                }
            }

            return userCustomer;
        }
    }
}