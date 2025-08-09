using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.UsersViewModel
{
    public class ChangeEmailViewModel : BaseViewModel
    {
        public string CurrentEmail { get; set; }
        public string NewEmail { get; set; }
    }
}
