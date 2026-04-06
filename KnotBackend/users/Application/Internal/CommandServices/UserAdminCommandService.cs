using System.Threading.Tasks;
using System;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.Commands;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;
using KnotBackend.shared.Domain.Repositories;

namespace KnotBackend.users.Application.Internal.CommandServices
{
    /// <summary>
    /// Command service implementation for <see cref="UserAdmin"/> operations.
    /// </summary>
    public class UserAdminCommandService : IUserAdminCommandService
    {
        private readonly IUserAdminRepository _userAdminRepository;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAdminCommandService"/> class.
        /// </summary>
        public UserAdminCommandService(IUserAdminRepository userAdminRepository, IUnitOfWork unitOfWork)
        {
            _userAdminRepository = userAdminRepository;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Updates an existing user admin.
        /// </summary>
        public async Task<UserAdmin?> Handle(UpdateUserAdminCommand command)
        {
            var userAdmin = await _userAdminRepository.GetByIdAsync(command.UserAdminId);

            if (userAdmin == null)
            {
                return null;
            }

            userAdmin.Update(
                command.Display,
                command.Email,
                command.AdminAccess,
                command.SecurityPin
            );

            await _userAdminRepository.UpdateAsync(userAdmin);
            await _unitOfWork.CompleteAsync();
            return userAdmin;
        }

        /// <summary>
        /// Adds or subtracts capital for a specific user admin.
        /// </summary>
        public async Task<UserAdmin?> UpdateUserAdminCapitalAsync(int userAdminId, decimal amountToAdd)
        {
            var userAdmin = await _userAdminRepository.GetByIdAsync(userAdminId);
            if (userAdmin == null)
            {
               
                throw new InvalidOperationException($"UserAdmin with ID {userAdminId} not found for capital update.");
            }

            
            if (amountToAdd >= 0)
            {
                userAdmin.AddCapital(amountToAdd);
            }
            else
            {
                
                userAdmin.DecreaseCapital(Math.Abs(amountToAdd));
            }
            
            await _userAdminRepository.UpdateAsync(userAdmin); 
            await _unitOfWork.CompleteAsync();
            return userAdmin;
        }
    }
}