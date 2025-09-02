using DigiShop.Core.Services.Users.PermissionsServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AuthorizeAttribute = System.Web.Mvc.AuthorizeAttribute;
using IAuthorizationFilter = Microsoft.AspNetCore.Mvc.Filters.IAuthorizationFilter;

namespace DigiShop.Core.Security
{

    public class PermissionCheckerAttribute : AuthorizeAttribute, IAuthorizationFilter
    {
        private readonly int _permissionId;

        public PermissionCheckerAttribute(int permissionId)
        {
            _permissionId = permissionId;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var permissionService =
                (IPermissionServices)context.HttpContext.RequestServices.GetService(typeof(IPermissionServices));

            
            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult(); 
                return;
            }

            var userName = context.HttpContext.User.Identity?.Name;

            
            if (!permissionService.CheckPermission(_permissionId, userName))
            {
                context.Result = new ForbidResult(); 
            }
        }
    }
}