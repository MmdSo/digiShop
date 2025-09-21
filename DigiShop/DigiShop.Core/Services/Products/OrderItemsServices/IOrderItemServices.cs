using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.OrderItemsServices
{
    public interface IOrderItemServices : IGenericRepository<OrderItems> 
    {
        IEnumerable<OrderItemViewModel> GetAllItems();
        Task<IEnumerable<OrderItemViewModel>> GetItemsByOrderId(long OrderId);
        OrderItemViewModel GetOrderItemById(long Id);
        Task<long> AddItem(OrderItemViewModel item);
        Task EditItem(OrderItemViewModel item);
        Task DeleteItem(long Id);
        Task<decimal> GetCartTotal(long orderId);
        Task EditQuantity(long ItemId, int quantity);
    }
}
