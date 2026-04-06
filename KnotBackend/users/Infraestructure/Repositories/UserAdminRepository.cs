using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Repositories;

namespace KnotBackend.users.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core repository implementation for <see cref="UserAdmin"/> entities.
    /// </summary>
    public class UserAdminRepository : IUserAdminRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserAdminRepository"/> class.
        /// </summary>
        public UserAdminRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns a user admin by ID.
        /// </summary>
        public async Task<UserAdmin> GetByIdAsync(int id)
        {
            return await _context.UserAdmins.FirstOrDefaultAsync(ua => ua.Id == id);
        }

        /// <summary>
        /// Returns all user admins.
        /// </summary>
        public async Task<IEnumerable<UserAdmin>> GetAllAsync()
        {
            return await _context.UserAdmins.ToListAsync();
        }

        /// <summary>
        /// Adds a user admin and saves changes.
        /// </summary>
        public async Task AddAsync(UserAdmin userAdmin)
        {
            await _context.UserAdmins.AddAsync(userAdmin);
            await _context.SaveChangesAsync(); 
        }

        /// <summary>
        /// Updates a user admin and saves changes.
        /// </summary>
        public async Task UpdateAsync(UserAdmin userAdmin)
        {
            _context.UserAdmins.Update(userAdmin);
            await _context.SaveChangesAsync(); 
        }

        /// <summary>
        /// Deletes a user admin by ID and saves changes when found.
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var userAdminToDelete = await _context.UserAdmins.FirstOrDefaultAsync(ua => ua.Id == id);
            if (userAdminToDelete != null)
            {
                _context.UserAdmins.Remove(userAdminToDelete);
                await _context.SaveChangesAsync(); 
            }
        }
    }
}