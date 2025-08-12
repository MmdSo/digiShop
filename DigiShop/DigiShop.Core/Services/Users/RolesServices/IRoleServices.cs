using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Users.RolesServices
{
    public interface IRoleServices : IGenericRepository<Role>
    {
        IEnumerable<RoleViewModel> GetAllRoles();
        RoleViewModel GetRoleById(long Id);
        Task<long> AddRole(RoleViewModel role);
        Task EditRole(RoleViewModel role);
        Task DeleteRole(long Id);

        List<long> GetRolePermissions(long? RoleId);
        Task AddPermissionsToRole(long roleId, List<long> permissions);
        Task UpdatePermissionsRole(long roleId, List<long> permissions);
        bool CheckPermission(long permissionId, string userName);
    }
}
