using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Users
{
    public class Role : BaseEntities
    {
        public string RoleName { get; set; }

        #region relations
        public ICollection<RolePermissions> RolePermission { get; set; }
        #endregion
    }
}
