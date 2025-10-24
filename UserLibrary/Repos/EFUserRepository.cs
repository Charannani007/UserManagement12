using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserLibrary.Models;

namespace UserLibrary.Repos
{
    public class EFUserRepository : IUserRepository
    {
        UserDBContext ctx = new UserDBContext();
        public async Task<UserRole> Login(string userId, string password)
        { 
            try
            {
                var user = await (from u in ctx.Users
                                  where u.UserId == userId && u.Password == password
                                  select u).FirstOrDefaultAsync();

                if (user != null)
                {
                    var role = await (from ur in ctx.UserRoles
                                      where ur.UserId == userId
                                      select ur).FirstOrDefaultAsync();

                    if (role != null)
                        return role;
                    else
                        throw new Exception("User role not found");
                }
                else
                {
                    throw new Exception("Invalid credentials");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public async Task Register(string userId, string password)
        {
            try
            {
                var user = new User()
                {
                    UserId = userId,
                    Password = password
                };
                await ctx.Users.AddAsync(user);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
