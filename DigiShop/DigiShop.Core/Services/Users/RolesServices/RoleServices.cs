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

namespace DigiShop.Core.Services.Users.RolesServices
{
    public class RoleServices : GenericRepository<Role>, IRoleServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public RoleServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task AddPermissionsToRole(long roleId, List<long> permissions)
        {
            foreach(var p in permissions)
            {
                _context.RolePermissions.Add(new RolePermissions()
                {
                    PermissionId = p,
                    RoleId = roleId
                });
            }
            await SaveChanges();
        }

        public async Task<long> AddRole(RoleViewModel role)
        {
            var ro = _mapper.Map<RoleViewModel , Role>(role);
            await AddEntity(ro);
            await SaveChanges();
            return ro.Id;
        }

        public bool CheckPermission(long permissionId, string userName)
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

        public async Task DeleteRole(long Id)
        {
            var role = _context.Role.SingleOrDefault(r => r.Id == Id);
            role.IsDeleted = true;

            EditEntity(role);
            await SaveChanges();
        }

        public async Task EditRole(RoleViewModel role)
        {
            var ro = _mapper.Map<RoleViewModel, Role>(role);
            EditEntity(ro);
            await SaveChanges();
        }

        public IEnumerable<RoleViewModel> GetAllRoles()
        {
            var role = _mapper.Map<IEnumerable<Role>, IEnumerable<RoleViewModel>>(GetAll());
            return role;
        }

        public RoleViewModel GetRoleById(long Id)
        {
            var role = _mapper.Map<Role, RoleViewModel>(GetAll().SingleOrDefault(p => p.Id == Id));
            return role;
        }

        public List<long> GetRolePermissions(long? RoleId)
        {
            return _context.RolePermissions
                .Where(r => r.RoleId == RoleId)
                .Select(r => r.PermissionId).ToList();
        }

        public async Task UpdatePermissionsRole(long roleId, List<long> permissions)
        {
            _context.RolePermissions.Where(p => p.RoleId == roleId)
                .ToList().ForEach(p => _context.RolePermissions.Remove(p));

            await AddPermissionsToRole(roleId, permissions);
        }
    }
}
