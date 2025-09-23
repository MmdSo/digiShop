using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.SetingViewModel
{
    public class ContactsViewModel : BaseViewModel
    {
        public string Number { get; set; }
        public string Email { get; set; }
        public string Information { get; set; }
    }
}
