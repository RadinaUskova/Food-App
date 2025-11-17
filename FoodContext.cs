using BussinesLayer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class FoodContext : IDb<Food, int>
    {
        private readonly AppDbContext _appDbContext;

        public FoodContext(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }

        public async Task CreateAsyncy(Food item)
        {
            try
            {
                //User userFromDb = await _appDbContext.Users.FindAsync(item.UserId);

                //if (userFromDb != null)
                //{
                //    item.User = userFromDb;
                //}

                _appDbContext.Foods.Add(item);
                await _appDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Food> ReadAsync(int key, bool useNavigationalProperties = false, bool isReadOnly = true)
        {
            try
            {
                IQueryable<Food> query = _appDbContext.Foods;

                if (useNavigationalProperties)
                {
                    query = query.Include(f => f.User);
                }

                if (isReadOnly)
                {
                    query = query.AsNoTrackingWithIdentityResolution();
                }

                return await query.FirstOrDefaultAsync(f => f.Id == key);
            }
            catch (Exception )
            {
                throw;
            } 
        }

        public async Task<ICollection<Food>> ReadAllAsync(bool useNavigationalProperties = false, bool isReadOnly = true)
        {
            try
            {
                IQueryable<Food> query = _appDbContext.Foods;

                if (useNavigationalProperties)
                {
                    query = query.Include(f => f.User);
                }

                if (isReadOnly)
                {
                    query = query.AsNoTrackingWithIdentityResolution();
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Food item, bool useNavigationalProperties = false)
        {
            try
            {
                Food foodFromDb = await ReadAsync(item.Id, useNavigationalProperties, false);

                _appDbContext.Entry(foodFromDb).CurrentValues.SetValues(item);

                if (useNavigationalProperties)
                {
                    User userFromDb = await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == item.UserId);

                    if (userFromDb != null)
                    {
                        foodFromDb.User = userFromDb;
                    }
                    else
                    {
                        foodFromDb.User = item.User;
                    }
                }

                await _appDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeleteAsync(int key)
        {
            try
            {
                Food foodFromDb = await ReadAsync(key, false, false);

                if (foodFromDb == null)
                {
                    throw new ArgumentException("The food you are trying to delete does not exist in the database!");
                }

                _appDbContext.Remove(foodFromDb);
                await _appDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
