using AutoMapper;
using DigiShop.Core.Security;
using DigiShop.Core.Services.Users.RolesServices;
using DigiShop.Core.Services.Users.UsersServices;
using DigiShop.Core.Tools;
using DigiShop.Core.ViewModels.UsersViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DigiShop.Core.Services.Users.PermissionsServices;

namespace DigiShop.Controllers
{
    #region User
    [Route("api/[controller]")]
    [ApiController]
    public class UserApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUserServices _userService;
        private readonly IConfiguration _config;
        public UserApiController(IMapper mapper , IUserServices userService , IConfiguration config)
        {
            _mapper = mapper;
            _userService = userService;
            _config = config;
        }

        public List<UserViewModel> userViewModel { get; set; }

        [HttpGet]
        public List<UserViewModel> GetUsers()
        {
            userViewModel = _userService.GetAllUsers().ToList();
            return userViewModel;
        }

        [HttpGet("{Id}")]
        public ActionResult<UserViewModel> GetUserById(long Id)
        {
            var user = _userService.GetUserById(Id);
            if(user == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(user);
            }
        }


        [HttpPost("AddUser")]
        public async Task<long> AddUser([FromForm]UserViewModel user)
        {
            var us = _userService.AddUser(user);
            return await us;
        }


        [HttpGet("GetUserIdByUserName")]
        public ActionResult<long> GetUserIdByUserName([FromQuery]string Name)
        {
            var user = _userService.UserNameExist(Name);
            if(!user)
            {
                return NotFound();
            }

            var us = _userService.GetUserIdByUserName(Name);
            return  Ok(us);
        }

        [HttpGet("UserNameExist")]
        public IActionResult UserNameExist([FromQuery]string userName)
        {
            if(userName == null)
            {
                return BadRequest();
            }

            var user = _userService.UserNameExist(userName);
            return Ok();
        }

        [HttpGet("GetUserByProfileId")]
        public ActionResult<ProfileViewModel> GetUserByProfileId([FromQuery] long profileId)
        {
            var user = _userService.GetUserByIdProfil(profileId);
            if (user == null )
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpGet("GetUserByIdChangeEmail")]
        public ActionResult<ChangeEmailViewModel> GetUserByIdChangeEmail(long id)
        {
            var user = _userService.GetUserByIdChangeEmail(id);
            if (user == null)
                return NoContent();

            return Ok(user);
        }

        [HttpGet("GetUserByIdChangePassword")]
        public async Task<IActionResult> GetUserByIdChangePassword([FromQuery] ChangePasswordViewModel pass)
        {
            var userId = Convert.ToInt64(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var password = _userService.GetUserByIdChangePassword(pass, userId);
            return Ok(password);
        }

        
        [HttpPost("UserLogin")]
        public IActionResult UserLogin([FromForm] LoginViewModel login)
        {
            if (login.Password != null && login.UserName != null)
            {
                var user = _userService.Login(login);

                if (user == null)
                {
                    return Unauthorized();
                }
                return Ok();
            }
            return Unauthorized("username and password dosnt mathch !");
        }

        [HttpPost("LoginJWT")]
        public IActionResult LoginJWT([FromQuery] LoginViewModel login)
        {
            string pass = PasswordHelper.EncodePasswordMd5(login.Password);
            if (login.UserName != null && pass != null)
            {
                var user = _userService.Login(login);
                if(user == null)
                {
                    return NotFound();
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name ,login.UserName),
                        new Claim(ClaimTypes.Email , user.Email ?? ""),
                        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                    }),
                    Expires = DateTime.UtcNow.AddMinutes(60),
                    Issuer = _config["JwtSettings:Issuer"],
                    Audience = _config["JwtSettings:Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new { Token = tokenString });
            }

            return Unauthorized("username and password dosnt mathch !");
        }


        [HttpPost("UserRegister")]
        public async Task<IActionResult> UserRegister([FromForm] RegisterViewModel register)
        {
            if (_userService.UserNameExist(register.UserName))
            {
                return BadRequest("This UserName taken befor!");
            }
            var user = await _userService.Register(register);
            return Ok(user);
        }

        [HttpPut("EditUser")]
        public async Task<IActionResult> EditUser([FromForm]UserViewModel user , long id)
        {
            var existUser = _userService.GetUserById(id);
            string pass = PasswordHelper.EncodePasswordMd5(user.Password);
            if (existUser == null)
            {
                return NotFound("User not found !");
            }

            existUser.UserName = user.UserName;
            existUser.FirstName = user.FirstName;
            existUser.LastName = user.LastName;
            existUser.Email = user.Email;
            existUser.phoneNumber = user.phoneNumber;
            existUser.Password = pass;
            existUser.RoleId = user.RoleId;

            await _userService.EditUser(existUser);

            return Ok();
        }


        [HttpPut("EditProfile")]
        public async Task<IActionResult> EditProfile([FromForm] ProfileViewModel prof, long id, IFormFile AvatarImg)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
            {
                return NotFound("User not found!");
            }

            user.phoneNumber = prof.phoneNumber;
            user.LastName = prof.LastName;
            user.FirstName = prof.FirstName;

            string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(AvatarImg.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Images/Avatar", fileName);

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await AvatarImg.CopyToAsync(stream);
            }


            user.Avatar = "/Images/Avatar" + fileName;

            var us = _mapper.Map<UserViewModel, ProfileViewModel>(user);
            await _userService.EditProfile(us, AvatarImg);

            return Ok();
        }


        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var us = _userService.GetUserById(id);

            if (us == null)
            {
                return NotFound(new { message = "User Not found !" });
            }

            await _userService.DeleteUser(id);

            return Ok();
        }


        [HttpPost("AddRoleIdToUserFromApi")]
        public IActionResult AddRoleIdToUserFromApi([FromBody] List<long> roleId, [FromQuery] long userId)
        {
            if (roleId == null || !roleId.Any())
                return BadRequest("Dont get any Role!");

            _userService.AddRoleToUser(roleId, userId);

            return Ok();
        }


        [HttpGet("GetUserRolesByUserIdFromApi")]
        public async Task<IActionResult> GetUserRolesByUserIdFromApi([FromQuery] long id)
        {
            var user = _userService.GetRolesByUserId(id);

            return Ok(user);
        }

        [HttpPut("UpdateUserRoles")]
        public IActionResult UpdateUserRoles(long userId, [FromBody] List<long> roles)
        {
            if (roles == null || !roles.Any())
            {
                return BadRequest(new { message = "Role list cannot be empty" });
            }

            _userService.UpdateUserRoles(userId, roles);

            return Ok(new { message = "User roles updated successfully" });
        }


    }
    #endregion

    #region Role
    [Route("api/[controller]")]
    [ApiController]
    public class RoleApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IRoleServices _roleService;

        public RoleApiController(IMapper mapper , IRoleServices roleService)
        {
            _mapper = mapper;
            _roleService = roleService;
        }

        public List<RoleViewModel> roleViewModel { get; set; }


        [HttpGet]
        public List<RoleViewModel> GetAllRoles()
        {
            roleViewModel = _roleService.GetAllRoles().ToList();
            return roleViewModel;
        }

        [HttpGet("{id}")]
        public ActionResult<RoleViewModel> GetRoleById(long id)
        {
            var role = _roleService.GetRoleById(id);
            if (role == null)
                return NotFound(role);
            else
                return Ok(role);
        }

        [HttpPost("AddRole")]
        public async Task<long> AddRole([FromForm] RoleViewModel role)
        {
            return await _roleService.AddRole(role);

        }

        [HttpPut("EditRoles")]
        public async Task<IActionResult> EditRoles(long id, [FromForm] RoleViewModel role)
        {
            var ro = _roleService.GetRoleById(id);
            if (ro == null)
            {
                return NotFound("Role not Found!");
            }
            await _roleService.EditRole(role);

            return Ok();
        }

        [HttpDelete("DeleteRole")]
        public async Task<IActionResult> DeleteRole(long id)
        {
            var ro = _roleService.GetRoleById(id);

            if (ro == null)
            {
                return NotFound(new { message = " Role Not found !" });
            }
            await _roleService.DeleteRole(id);

            return Ok();
        }

        [HttpGet("GetRolePermissinsByApi")]
        public async Task<IActionResult> GetRolePermissinsByApi([FromQuery] long roleId)
        {
            if (roleId <= 0)
            {
                return BadRequest("Invalid RoleId!");
            }

            var permissions = _roleService.GetRolePermissions(roleId);

            if (permissions == null || !permissions.Any())
            {
                return NotFound("No permissions found for this role!");
            }

            return Ok(permissions);
        }


        [HttpPost("AddPermissionToRoleByApi")]
        public IActionResult AddRolePermissionByApi(long roleId, [FromQuery] List<long> permissions)
        {
            if (permissions == null || !permissions.Any())
                return BadRequest("Dont get any Permissions!");

            _roleService.AddPermissionsToRole(roleId, permissions);

            return Ok();
        }


        [HttpPut("UpdatePermissionToRoleByApi")]
        public IActionResult UpdatePermissionToRoleByApi(long roleId, [FromQuery] List<long> permissions)
        {
            if (permissions == null || !permissions.Any())
                return BadRequest("Dont get any Permissions!");

            _roleService.UpdatePermissionsRole(roleId, permissions);

            return Ok();
        }


        [HttpGet("CheckUserPermission")]
        public IActionResult CheckUserPermission([FromQuery] long permissionId, [FromQuery] string userName)
        {
            if (string.IsNullOrEmpty(userName))
                return BadRequest("Please Write an UserName !");

            bool hasPermission = _roleService.CheckPermission(permissionId, userName);
            if (hasPermission)
            {
                return Ok();
            }
            else
            {
                return BadRequest("You dont have a permission !");
            }
        }
    }
    #endregion

    #region Permissions
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsApiControler : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IPermissionServices _permissionService;

        public PermissionsApiControler(IMapper mapper , IPermissionServices permissionService)
        {
            _mapper = mapper;
            _permissionService = permissionService;
        }

        public List<PermissionViewModel> permissionViewModel { get; set; }


        [HttpGet]
        public List<PermissionViewModel> GetAllPermissions()
        {
            permissionViewModel = _permissionService.GetAllPermission().ToList();
            return permissionViewModel;
        }

        [HttpGet("{id}")]
        public ActionResult<PermissionViewModel> GetPermissionById(long id)
        {
            var permission = _permissionService.GetPermissionById(id);
            if (permission == null)
                return NotFound(permission);
            else
                return Ok(permission);
        }

        [HttpGet("CheckUserPermission")]
        public IActionResult CheckUserPermission([FromQuery] int permissionId, [FromQuery] string userName)
        {
            if (string.IsNullOrEmpty(userName))
                return BadRequest("Please Write an UserName !");

            bool hasPermission = _permissionService.CheckPermission(permissionId, userName);
            if (hasPermission)
            {
                return Ok();
            }
            else
            {
                return BadRequest("You dont have a permission !");
            }
        }
    }
    #endregion
}
