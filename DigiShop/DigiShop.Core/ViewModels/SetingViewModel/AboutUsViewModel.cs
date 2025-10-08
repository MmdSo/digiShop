using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.SetingViewModel
{
    public class AboutUsViewModel : BaseViewModel
    {
        public string Number { get; set; }
        public string Email { get; set; }
        public string Information { get; set; }
        public string FullName { get; set; }
        public string? UserImage { get; set; }
    }
}
