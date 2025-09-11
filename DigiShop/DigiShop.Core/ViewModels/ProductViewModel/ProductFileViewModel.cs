using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class ProductFileViewModel : BaseViewModel
    {
        public long ProductId { get; set; }
        public string FileName { get; set; }
        public string Format { get; set; }
        public string? FileData { get; set; }
        public string Volume { get; set; }
    }
}
