using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class DiscountCodeViewModel :BaseViewModel
    {
        public string Code { get; set; }
        public decimal Percent { get; set; }
        public DateTime ExpireDate { get; set; }
        public int MaxUsedCount { get; set; }
    }
}
