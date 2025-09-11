using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class AddOrderItemRequest
    {
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
