using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.UsedDiscountCodesSerVices
{
    internal interface IUsedDiscountCodeServices : IGenericRepository<UsedDiscountCode>
    {
        IEnumerable<UsedDiscountCodeViewModel> GetAllByUserId(long UserId);
        IEnumerable<UsedDiscountCodeViewModel> GetAllByCodeId(long CodeId);
        Task DeleteCode(long Id);
    }
}
