using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Sale.CartsServices
{
    public interface ICartServices : IGenericRepository<Cart>
    {
        IEnumerable<CartViewModel> GetAllCarts();
        CartViewModel GetCartById(long id);
        Task <CartViewModel> GetActivCartByUSerId(long userId);
        Task<long> AddCart(CartViewModel cart);
        Task EditCart(CartViewModel cart);
        Task DeleteCart(long id);
    }
}
