using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class CategoryViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string? CategoryImage { get; set; }
    }
}
