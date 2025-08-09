using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.UsersViewModel
{
    public class LoginViewModel : BaseViewModel
    {
        public string UserName { get; set; }
        public string? Email { get; set; }
        public string Password { get; set; }
        public bool? RememberMe { get; set; }
        public string? phoneNumber { get; set; }
    }
}
