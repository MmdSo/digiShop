using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Sale.CartItemsServices
{
    public interface ICartItemServices : IGenericRepository<CartItems>
    {
        IEnumerable<CartItemViewModel> GetAllItems();
        CartItemViewModel GetItemById(long Id);
        Task<IEnumerable<CartItemViewModel>> GetItemsByCartId(long CartId);
        Task<long> AddCartItem(CartItemViewModel item);
        Task EditItems(CartItemViewModel item);
        Task DeleteItem(long Id);
        Task<CartItemViewModel> GetItemsByCartAndProductId(long cartId , long productId);
        Task EditQuantity(long ItemId , int quantity);
        Task<decimal> GetCartTotal(long cartId);
    }
}
