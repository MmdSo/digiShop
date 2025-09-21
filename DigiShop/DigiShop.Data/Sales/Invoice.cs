using DigiShop.Data.Context;
using DigiShop.Data.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Sales
{
    public class Invoice : BaseEntities
    {
        public long OrderId { get; set; }
        public long UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SubTotal { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal? Discount { get; set; }

        #region relations
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        #endregion
    }
}
