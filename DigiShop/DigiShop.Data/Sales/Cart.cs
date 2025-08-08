using DigiShop.Data.Context;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Sales
{
    public class Cart : BaseEntities
    {
        public long UserId { get; set; }


        #region relations
        [ForeignKey("UserId")]
        public User User { get; set; }

        public ICollection<CartItems> Item { get; set; }
        #endregion
    }
}
