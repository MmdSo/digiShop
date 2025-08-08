using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Users
{
    public class UserRoles : BaseEntities
    {
        public long UserId { get; set; }
        public long RoleId { get; set; }

        #region relations
        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("RoleId")]
        public Role Role { get; set; }
        #endregion
    }
}
