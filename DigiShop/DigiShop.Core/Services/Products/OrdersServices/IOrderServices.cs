using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.OrdersServices
{
    public interface IOrderServices : IGenericRepository<Order>  
    {
        IEnumerable<OrderViewModel> GetAllOrders();
        OrderViewModel GetOrderById(long Id);
        Task<IEnumerable<OrderViewModel>> GetAllOrdersByUserId(long UserId);
        Task<long> AddOrder(OrderViewModel order);
        Task EditOrder(OrderViewModel order);
        Task DeleteOrder(long Id);
        Task AddItemToOrder(OrderItemViewModel order , long UserId);
        Task RemoveItemInOrder(long orderId, long itemId);
        Order GetOpenOrder(long userId);
        Task<Order> CreateOrder(long userId);
        Task<bool> MarkOrderAsPaid (long OrderId , string? DiscountCode);
    }
}
