using DigiShop.Data.Context;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class Order : BaseEntities
    {
        public long UserId { get; set; }
        public decimal? TotalPrice { get; set; }
        public bool IsPayed { get; set; }

        #region relations
        public User User { get; set; }
        public ICollection<OrderItems> Items { get; set; }
        #endregion
    }
}
