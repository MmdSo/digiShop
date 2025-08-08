using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class UsedDiscountCode : BaseEntities
    {
        public long UserId { get; set; }
        public long CodeId { get; set;}
    }
}
