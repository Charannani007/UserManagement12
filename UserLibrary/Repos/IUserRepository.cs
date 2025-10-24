using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserLibrary.Models;

namespace UserLibrary.Repos
{
    public interface IUserRepository
    {
        Task Register(string userId, string password);
        Task<UserRole> Login(string userId, string password);

    }
}
