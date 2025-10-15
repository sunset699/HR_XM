using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface IMenuService
    {
        Task<List<MenuView>> GetMenuForRoleAsync(int roleId);
    }
}
