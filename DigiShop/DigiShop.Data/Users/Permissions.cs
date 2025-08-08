using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Users
{
    public class Permissions : BaseEntities
    {
        public string PermissionName { get; set; }
    }
}
