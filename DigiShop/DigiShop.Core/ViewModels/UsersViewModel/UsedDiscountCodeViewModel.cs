using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.UsersViewModel
{
    public class UsedDiscountCodeViewModel : BaseViewModel
    {
        public long UserId { get; set; }
        public long CodeId { get; set; }
    }
}
