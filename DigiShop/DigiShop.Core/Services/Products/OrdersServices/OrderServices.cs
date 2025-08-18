using AutoMapper;
using DigiShop.Core.Services.Products.OrderItemsServices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.OrdersServices
{
    public class OrderServices : GenericRepository<Order>, IOrderServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        private readonly IOrderItemServices _orderServices;
        public OrderServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddItemToOrder(OrderItemViewModel order, long OrderId)
        {
            var or = GetOrderById(OrderId);
            if (or == null)
            {
                return;
            }
            var orderItem = _mapper.Map<OrderItemViewModel>(order);
            orderItem.OrderId = OrderId;

            await _orderServices.AddItem(orderItem);
            await _orderServices.SaveChanges(); 
        }

        public async Task<long> AddOrder(OrderViewModel order)
        {
            var or = _mapper.Map<OrderViewModel , Order>(order);
            await AddEntity(or);
            await SaveChanges();
            return or.Id;
        }

        public async Task DeleteOrder(long Id)
        {
            var order = GetOrderById(Id);
            var or = _mapper.Map<Order>(order);
            or.IsDeleted = true;

            EditEntity(or);
            await SaveChanges();
        }

        public async Task EditOrder(OrderViewModel order)
        {
            var or = _mapper.Map<OrderViewModel, Order>(order);
            EditEntity(or);
            await SaveChanges();
        }

        public IEnumerable<OrderViewModel> GetAllOrders()
        {
            var order = _mapper.Map<IEnumerable<Order>, IEnumerable<OrderViewModel>>(GetAll());
            return order;
        }

        public async Task<IEnumerable<OrderViewModel>> GetAllOrdersByUserId(long UserId)
        {
            var order = _mapper.Map<IEnumerable<Order>, IEnumerable<OrderViewModel>>(GetAll().Where(o => o.UserId == UserId));
            return order;
        }

        public OrderViewModel GetOrderById(long Id)
        {
            var order = _mapper.Map<Order , OrderViewModel>(GetEntityById(Id));
            return order;
        }

        public async Task RemoveItemInOrder(long orderId, long itemId)
        {
            var item = _context.OrderItems.FirstOrDefault(i => i.Id == itemId && i.OrderId == orderId);

            if (item == null)
            {
                return; 
            }

            _context.OrderItems.Remove(item);
            await SaveChanges();
        }
    }
}
