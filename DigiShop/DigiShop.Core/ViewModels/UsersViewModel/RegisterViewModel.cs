using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.UsersViewModel
{
    public class RegisterViewModel : BaseViewModel
    {
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string? phoneNumber { get; set; }
        public string? ActiveCode { get; set; }
    }
}
