using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface IUserServices
    {
        Task<List<User>> GetUsersAsync();
        Task<List<User>> GetRolesAsync();
        Task<bool> AddUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int userId);
        Task<User> LoginAsync(string userName, string password);
    }
}
