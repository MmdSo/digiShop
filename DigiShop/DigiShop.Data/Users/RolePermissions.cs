using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Users
{
    public class RolePermissions : BaseEntities
    {
        public long RoleId { get; set; }
        public long PermissionId { get; set; }

        #region relation 
        [ForeignKey("RoleId")]
        public Role Role { get; set; }

        [ForeignKey("PermissionId")]
        public Permissions Permission { get; set; }
        #endregion
    }
}
