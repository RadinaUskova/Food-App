using BussinesLayer;
using DataLayer;
using Microsoft.AspNetCore.Identity;
using System.Data;

namespace ServiceLayer
{
    public class IdentityManager
    {
        private readonly IdentityContext _context;

        public IdentityManager(IdentityContext context)
        {
            _context = context;
        }

        public async Task<Tuple<IdentityResult, User>> CreateUserAsync(string username, string password, string email, string phoneNumber, Role role)
        {
            return await _context.CreateUserAsync(username, password, email, phoneNumber, role);
        }

        public async Task<User> LogInUserAsync(string username, string password)
        {
            return await _context.LogInUserAsync(username, password);
        }

        public async Task<User> ReadUserAsync(string key, bool useNavigationalProperties = false)
        {
            return await _context.ReadUserAsync(key, useNavigationalProperties);
        }

        public async Task<IEnumerable<User>> ReadAllUsersAsync(bool useNavigationalProperties = false)
        {
            return await _context.ReadAllUsersAsync(useNavigationalProperties);
        }

        public async Task UpdateUserAsync(string id, string username, string email, string phoneNumber)
        {
            await _context.UpdateUserAsync(id, username,email, phoneNumber);
        }

        public async Task DeleteUserByNameAsync(string username)
        {
            await _context.DeleteUserByNameAsync(username);
        }

        public async Task<User> FindUserByNameAsync(string username)
        {
            return await _context.FindUserByNameAsync(username);
        }

    }
}
