using AutoMapper;
using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Users.PermissionsServices
{
    public class PermissionServices : GenericRepository<Permissions>, IPermissionServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public PermissionServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public bool CheckPermission(int permissionId, string userName)
        {
            long userId = _context.User.Single(u => u.UserName == userName).Id;

            List<long> UserRoles = _context.userRoles
                .Where(r => r.UserId == userId).Select(r => r.RoleId).ToList();

            if (!UserRoles.Any())
                return false;

            List<long> RolesPermission = _context.RolePermissions
                .Where(p => p.PermissionId == permissionId)
                .Select(p => p.RoleId).ToList();

            return RolesPermission.Any(p => UserRoles.Contains(p));
        }

        public IEnumerable<PermissionViewModel> GetAllPermission()
        {
            var PE = _mapper.Map<IEnumerable<Permissions>, IEnumerable<PermissionViewModel>>(GetAll());
            return PE;
        }

        public PermissionViewModel GetPermissionById(long Id)
        {
            var permissions = _mapper.Map<Permissions, PermissionViewModel>(GetAll().SingleOrDefault(p => p.Id == Id));

            return permissions;
        }
    }
}
