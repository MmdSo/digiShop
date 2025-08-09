using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.UsersViewModel
{
    public class ChangePasswordViewModel : BaseViewModel
    {
        public string NewPassword { get; set; }
        public string CurrentPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
