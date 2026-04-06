using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Repositories;

namespace KnotBackend.users.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository implementation for <see cref="UserCustomer"/> entities.
    /// </summary>
    public class UserCustomerRepository : BaseRepository<UserCustomer>, IUserCustomerRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserCustomerRepository"/> class.
        /// </summary>
        public UserCustomerRepository(AppDbContext context) : base(context)
        {
        }

        public new async Task<UserCustomer> GetByIdAsync(int id)
        {
            return await this.Context.UserCustomers
                .FirstOrDefaultAsync(uc => uc.Id == id);
        }

       public new async Task<IEnumerable<UserCustomer>> GetAllAsync()
        {
            return await this.Context.UserCustomers
                .ToListAsync();
        }

        /// <summary>
        /// Adds a user customer to the DbContext.
        /// </summary>
        public new async Task AddAsync(UserCustomer userCustomer)
        {
            await this.Context.UserCustomers.AddAsync(userCustomer);
        }

        /// <summary>
        /// Marks a user customer as modified in the DbContext.
        /// </summary>
        public new async Task UpdateAsync(UserCustomer userCustomer)
        {
            this.Context.Entry(userCustomer).State = EntityState.Modified;
            await Task.CompletedTask; 
        }

        /// <summary>
        /// Marks a user customer for deletion in the DbContext.
        /// </summary>
        public new async Task DeleteAsync(UserCustomer userCustomer)
        {
            this.Context.UserCustomers.Remove(userCustomer);
            await Task.CompletedTask; 
        }

        public async Task<UserCustomer> GetByUsernameAsync(string username)
        {
            return await this.Context.UserCustomers
                .FirstOrDefaultAsync(uc => uc.Username == username);
        }

        public async Task<UserCustomer> GetByEmailAsync(string email)
        {
            return await this.Context.UserCustomers
                .FirstOrDefaultAsync(uc => uc.Email == email);
        }

        /// <summary>
        /// Checks whether a username already exists.
        /// </summary>
        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            return await this.Context.UserCustomers.AnyAsync(uc => uc.Username == username);
        }

        /// <summary>
        /// Checks whether an email already exists.
        /// </summary>
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await this.Context.UserCustomers.AnyAsync(uc => uc.Email == email);
        }
    }
}