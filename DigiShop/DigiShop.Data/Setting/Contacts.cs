using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Setting
{
    public class Contacts : BaseEntities
    {
        public string Number { get; set; }
        public string Email { get; set; }
        public string Information { get; set; }
    }
}
