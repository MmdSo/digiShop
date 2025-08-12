using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.DiscountCodesServices
{
    public interface IDiscountCodeServices : IGenericRepository<DiscountCode>
    {
        IEnumerable<DiscountCodeViewModel> GetAllCodes();
        DiscountCodeViewModel GetDiscountCodeById(long Id);
        Task<DiscountCodeViewModel> GetDiscountcodeByCode(string? code);
        Task<bool> IsValidAsync(string code, long userId);
        Task<long> AddDiscountCode(DiscountCodeViewModel code);
        Task EditDiscountCode(DiscountCodeViewModel code);
        Task DeleteCode(long Id);
    }
}
