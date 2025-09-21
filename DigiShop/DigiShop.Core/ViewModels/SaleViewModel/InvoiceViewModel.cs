using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.SaleViewModel
{
    public class InvoiceViewModel : BaseViewModel
    {
        public long OrderId { get; set; }
        public long UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SubTotal { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal? Discount { get; set; }
    }
}
