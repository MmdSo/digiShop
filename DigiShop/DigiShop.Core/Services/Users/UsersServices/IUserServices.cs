using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Users;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Users.UsersServices
{
    public interface IUserServices : IGenericRepository<User>
    {
        IEnumerable<UserViewModel> GetAllUsers();
        UserViewModel GetUserById(long Id);
        long GetUserIdByUserName(string Name);
        bool UserNameExist(string Name);
        ProfileViewModel GetUserByIdProfil(long? Id);
        Task<ChangeEmailViewModel> GetUserByIdChangeEmail(long Id);
        Task GetUserByIdChangePassword(ChangePasswordViewModel pass, long userId);
        Task<long> AddUser(UserViewModel User);
        LoginViewModel Login(LoginViewModel Login);
        Task<long> Register(RegisterViewModel Register);
        Task EditUser(UserViewModel User);
        Task EditProfile(ProfileViewModel Profile , IFormFile AvatarImg);
        Task DeleteUser(long Id);
        void AddRoleToUser(List<long> RoleId, long UserId );
        List<long> GetRolesByUserId(long UserId);
        void UpdateUserRoles(long userId, List<long> Roles);
        Task<User?> GetUserByRefreshToken(string refreshToken);
        Task UpdateUser(User user);
    }
}
