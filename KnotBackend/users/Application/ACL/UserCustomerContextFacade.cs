using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Domain.Model.Queries;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;
using KnotBackend.users.Interfaces.ACL;

namespace KnotBackend.users.Application.ACL
{
    /// <summary>
    /// ACL facade implementation for user-customer operations.
    /// </summary>
    public class UserCustomerContextFacade : IUserCustomerContextFacade
    {
        private readonly IUserCustomerCommandService _userCustomerCommandService;
        private readonly IUserCustomerQueryService _userCustomerQueryService;
        private readonly IUserCustomerRepository _userCustomerRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCustomerContextFacade"/> class.
        /// </summary>
        public UserCustomerContextFacade(
            IUserCustomerCommandService userCustomerCommandService,
            IUserCustomerQueryService userCustomerQueryService,
            IUserCustomerRepository userCustomerRepository
        )
        {
            _userCustomerCommandService = userCustomerCommandService;
            _userCustomerQueryService = userCustomerQueryService;
            _userCustomerRepository = userCustomerRepository;
        }

        /// <summary>
        /// Creates a user customer and returns its ID.
        /// </summary>
        public async Task<int> CreateUserCustomer(string display, string username, string email, string icon, string phrase)
        {
            var createCommand = new CreateUserCustomerCommand(display, username, email, icon, phrase);
            var userCustomer = await _userCustomerCommandService.Handle(createCommand);
            return userCustomer?.Id ?? 0;
        }

        /// <summary>
        /// Checks whether a user customer exists by ID.
        /// </summary>
        public async Task<bool> ExistsUserCustomerById(int id)
        {
            var query = new GetUserCustomerByIdQuery(id);
            var userCustomer = await _userCustomerQueryService.Handle(query);
            return userCustomer != null; 
        }

        public async Task<UserCustomerAclProfile?> GetUserCustomerProfileById(int id)
        {
            var userCustomer = await _userCustomerQueryService.Handle(new GetUserCustomerByIdQuery(id));
            if (userCustomer == null) return null;

            return new UserCustomerAclProfile(
                userCustomer.Id,
                userCustomer.Display,
                userCustomer.Username,
                userCustomer.Icon
            );
        }

        public async Task<bool> UpdateUsername(int id, string newUsername)
        {
            var userCustomer = await _userCustomerRepository.GetByIdAsync(id);
            if (userCustomer == null) return false;

            userCustomer.UpdateUsername(newUsername);
            await _userCustomerRepository.UpdateAsync(userCustomer);
            return true;
        }

        public async Task<bool> HasSellerPlanAsync(int id)
        {
            return await _userCustomerQueryService.HasSellerPlanAsync(id);
        }

        /// <summary>
        /// Adds capital to the target customer without committing transaction scope.
        /// </summary>
        public async Task<bool> AddCapitalToUserCustomerAsync(int id, decimal amount)
        {
            var userCustomer = await _userCustomerRepository.GetByIdAsync(id);
            if (userCustomer == null)
            {
                return false;
            }

            userCustomer.AddCapital(amount);
            await _userCustomerRepository.UpdateAsync(userCustomer);
            return true;
        }
    }
}