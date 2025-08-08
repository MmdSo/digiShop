using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class DiscountCode : BaseEntities
    {
        public string Code { get; set; }
        public decimal Percent { get; set; }
        public DateTime ExpireDate { get; set; }
        public int MaxUsedCount { get; set; }

        #region relations 
        public ICollection<UsedDiscountCode> UsedCodes { get;}
        #endregion
    }
}
