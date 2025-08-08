using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class Invoice : BaseEntities
    {
        public long OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string InvoiceNumber { get; set; }

        #region relations
        [ForeignKey("OrderId")]
        public Order Order { get; set; }
        #endregion
    }
}
