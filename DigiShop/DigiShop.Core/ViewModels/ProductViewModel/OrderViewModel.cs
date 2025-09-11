using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class OrderViewModel : BaseViewModel
    {
        public long UserId { get; set; }
        public decimal? TotalPrice { get; set; }
        public bool IsPayed { get; set; }
    }
}
