using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class OrderItems : BaseEntities
    {
        public long OrderId { get; set; }
        public long ProductId { get; set; }

        public string ProductName { get; set; }   
        public decimal Price { get; set; }        
        public int Quantity { get; set; }        
        public decimal TotalPrice { get; set; }


        #region relation
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }
        #endregion
    }
}
