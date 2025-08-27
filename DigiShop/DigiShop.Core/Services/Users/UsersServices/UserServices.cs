using AutoMapper;
using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Users;
using DigiShop.Core.Tools;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigiShop.Core.Security;

namespace DigiShop.Core.Services.Users.UsersServices
{
    public class UserServices : GenericRepository<User>, IUserServices
    {
        public readonly IMapper _mapper;
        public readonly AppDbContext _context;
        public UserServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public void AddRoleToUser(List<long> RoleId, long UserId)
        {
            foreach( var ro in RoleId)
            {
                _context.userRoles.Add(new UserRoles()
                {
                    UserId = UserId,
                    RoleId = ro
                });
            }
        }

        public async Task<long> AddUser(UserViewModel User)
        {
            var userName = _context.User.SingleOrDefault(u => u.UserName == User.UserName);
            if(userName != null)
            {
                return 0;
            }

            var person = _mapper.Map<UserViewModel, User>(User);

            person.Password = PasswordHelper.EncodePasswordMd5(person.Password);

            await AddEntity(person);
            await SaveChanges();
            return person.Id;
        }

        public async Task DeleteUser(long Id)
        {
            var user = _context.User.SingleOrDefault(u => u.Id == Id);
            EditEntity(user);
            await SaveChanges();
        }

        public async Task EditProfile(ProfileViewModel Profile, IFormFile AvatarImg)
        {
            if (AvatarImg != null)
            {
                Profile.Avatar = NameGenerator.GenerateUniqCode() + Path.GetExtension(AvatarImg.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Avatar", Profile.Avatar);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    AvatarImg.CopyTo(stream);
                }
                Tools.ImageConverter ImgResizer = new Tools.ImageConverter();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Avatar", Profile.Avatar);
            }

            var user = GetUserById(Profile.Id);

            user.Avatar = Profile.Avatar;
            user.LastName = Profile.LastName;
            user.FirstName = Profile.FirstName;
            user.phoneNumber = Profile.phoneNumber;

            EditEntity(_mapper.Map<UserViewModel, User>(user));

            await SaveChanges();
        }

        public async Task EditUser(UserViewModel User)
        {
            var person = _mapper.Map<UserViewModel, User>(User);

            person.Password = PasswordHelper.EncodePasswordMd5(person.Password);

            EditEntity(person);
            await SaveChanges();
        }

        public IEnumerable<UserViewModel> GetAllUsers()
        {
            var person = _mapper.Map<IEnumerable<User>, IEnumerable<UserViewModel>>(GetAll());
            return person;
        }

        public List<long> GetRolesByUserId(long UserId)
        {
            return _context.userRoles.Where(u => u.UserId == UserId).Select(u => u.RoleId).ToList();
        }

        public UserViewModel GetUserById(long Id)
        {
            var person = _mapper.Map<User , UserViewModel>(GetEntityById(Id));
            return person;
        }

        public async Task<ChangeEmailViewModel> GetUserByIdChangeEmail(long Id)
        {
            var user = _mapper.Map<UserViewModel, User>(GetUserById(Id));
            var Em = _mapper.Map<User, ChangeEmailViewModel>(user);

            Em.CurrentEmail = user.Email;

            return Em;
        }

        public async Task GetUserByIdChangePassword(ChangePasswordViewModel pass, long userId)
        {
            var person = _context.User.FirstOrDefault(u => u.Id == userId);
            if (person.Password == PasswordHelper.EncodePasswordMd5(pass.CurrentPassword))
            {
                person.Password = PasswordHelper.EncodePasswordMd5(pass.NewPassword);
            }


            EditEntity(person);
            await SaveChanges();
        }

        public ProfileViewModel GetUserByIdProfil(long? Id)
        {
            var user = _mapper.Map<User, ProfileViewModel>(GetEntityById(Id));
            return user;
        }

        public Task<User?> GetUserByRefreshToken(string refreshToken)
        {
            throw new NotImplementedException();
        }

        public long GetUserIdByUserName(string Name)
        {
            var user = _context.User.SingleOrDefault(u => u.UserName == Name).Id;
            return user;
        }

        public LoginViewModel Login(LoginViewModel Login)
        {
            string pass = PasswordHelper.EncodePasswordMd5(Login.Password);
            string userName = Login.UserName;

            var user = _mapper.Map<User, LoginViewModel>(GetAll().SingleOrDefault(u => u.UserName == userName && u.Password == pass));

            return user;
        }

        public async Task<long> Register(RegisterViewModel Register)
        {
            Register.Password = PasswordHelper.EncodePasswordMd5(Register.Password);
            var user = _mapper.Map<RegisterViewModel, User>(Register);


            await AddEntity(user);
            await SaveChanges();

            return user.Id;
        }

        public async Task UpdateUser(User user)
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync();
        }

        public void UpdateUserRoles(long userId, List<long> Roles)
        {
            _context.userRoles.Where(u => u.UserId == userId)
                .ToList().ForEach(r => _context.userRoles.Remove(r));

            AddRoleToUser(Roles, userId);
        }

        public bool UserNameExist(string Name)
        {
            var user = _context.User.SingleOrDefault(e => e.UserName == Name);
            if (user == null)
                return false;
            else
                return true;
        }
    }
}
