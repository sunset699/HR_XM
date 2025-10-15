using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace IServices
{
    public interface IRolesServices
    {
        Task<List<Roles>> GetRolesAsync();
        Task<bool> AddRoleAsync(Roles role);
        Task<bool> DeleteRoleAsync(int rolesId);

        //权限
        Task<bool> UpdateRoleAsync(Roles role);
        Task<Roles> GetRoleByIdAsync(int rolesId);
        Task<List<GroupMenu>> GetGroupMenusAsync();
        Task<List<Jurisdiction>> GetJurisdictionsAsync();
        Task<List<int>> GetRoleJurisdictionsAsync(int rolesId);
        Task<bool> UpdateRoleJurisdictionsAsync(int rolesId, List<int> jurisdictionIds);
    }
}
