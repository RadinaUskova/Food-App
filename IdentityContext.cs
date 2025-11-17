using BussinesLayer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class IdentityContext
    {
        UserManager<User> userManager;
        AppDbContext context;

        public IdentityContext(AppDbContext context, UserManager<User> userManager)
        {
            this.context = context;
            this.userManager = userManager;
        }

        public async Task<Tuple<IdentityResult, User>> CreateUserAsync(string username, string password, string email, string phoneNumber, Role role)
        {
            try
            {
                User user = new User(username, email, phoneNumber);
                IdentityResult result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    return new Tuple<IdentityResult, User>(result, user);
                }

                if (role == Role.Administrator)
                {
                    await userManager.AddToRoleAsync(user, Role.Administrator.ToString());
                }
                else
                {
                    await userManager.AddToRoleAsync(user, Role.User.ToString());
                }
                return new Tuple<IdentityResult, User>(IdentityResult.Success, user);
            }
            catch (Exception ex)
            {
                IdentityResult result = IdentityResult.Failed(new IdentityError() { Code = "Registration", Description = ex.Message });
                return new Tuple<IdentityResult, User>(result, null);
            }
        }

        public async Task<User> LogInUserAsync(string username, string password)
        {
            try
            {
                User user = await userManager.FindByNameAsync(username);

                if (user == null)
                {
                    return null;
                }

                IdentityResult result = await userManager.PasswordValidators[0].ValidateAsync(userManager, user, password);

                if (result.Succeeded)
                {
                    return await context.Users.FindAsync(user.Id);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<User> ReadUserAsync(string key, bool useNavigationalProperties = false)
        {
            try
            {
                return await userManager.FindByIdAsync(key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<User>> ReadAllUsersAsync(bool useNavigationalProperties = false)
        {
            try
            {
                return await context.Users.ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task UpdateUserAsync(string id, string username, string email, string phoneNumber)
        {
            try
            {
                User user = await context.Users.FindAsync(id);
                if (user == null)
                {
                    throw new Exception("User not found");
                }

                bool hasChanges = false;

                if (!string.IsNullOrEmpty(username) && user.UserName != username)
                {
                    user.UserName = username;
                    hasChanges = true;
                }
                if (!string.IsNullOrEmpty(email) && user.Email != email)
                {
                    user.Email = email;
                    hasChanges = true;
                }
                if (!string.IsNullOrEmpty(phoneNumber) && user.PhoneNumber != phoneNumber)
                {
                    user.PhoneNumber = phoneNumber;
                    hasChanges = true;
                }

                if (hasChanges)
                {
                    IdentityResult result = await userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                    {
                        throw new Exception($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeleteUserByNameAsync(string id)
        {
            try
            {
                User user = await FindUserByIdAsync(id);

                if (user == null)
                {
                    throw new InvalidOperationException("User not found for deletion!");
                }

                await userManager.DeleteAsync(user);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<User> FindUserByIdAsync(string id)
        {
            try
            {
                return await userManager.FindByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
