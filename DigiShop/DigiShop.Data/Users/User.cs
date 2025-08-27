using DigiShop.Data.Context;
using DigiShop.Data.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Users
{
    public class User : BaseEntities
    {
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public string? phoneNumber { get; set; }
        public string Password { get; set; }
        public string? Avatar { get; set; }
        public long? RoleId { get; set; }

        #region Relations 
        public ICollection<UserRoles> Roles { get; set; }

        public ICollection<Order> Order { get; set; }

        public ICollection<Reviews> Reviews { get; set; }
        #endregion
    }
}
