using AutoMapper;
using DigiShop.Core.Services.Products.OrderItemsServices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using Microsoft.EntityFrameworkCore;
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
        public OrderServices(AppDbContext context , IMapper mapper , IOrderItemServices orderServices) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _orderServices = orderServices;
        }

        public async Task AddItemToOrder(OrderItemViewModel item, long UserId)
        {
            var order = GetOpenOrder(UserId); 
            if(order == null)
            {
                order = await CreateOrder(UserId);
            }

            var product = _context.Product.FirstOrDefault(p => p.Id == item.ProductId);
            if (product == null)
                throw new Exception("product not found");


            item.OrderId = order.Id;
            item.Price = product.Price;
            item.ProductName = product.Title;
            item.TotalPrice = item.Price * item.Quantity;


            await _orderServices.AddItem(item);

            order.TotalPrice = _context.OrderItems.Where(i => i.OrderId == order.Id).Sum(i => i.TotalPrice);

            EditEntity(order);
            await SaveChanges();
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


        public Order GetOpenOrder(long userId)
        {
            return _context.Order.Include(o => o.Items).FirstOrDefault(o => o.UserId == userId && !o.IsPayed && !o.IsDeleted);
        }


        public async Task<Order> CreateOrder(long userId)
        {
            var order = new Order
            {
                UserId = userId,
                TotalPrice = 0,
                IsPayed = false,
                IsDeleted = false
            };
            await AddEntity(order);
            await SaveChanges();
            return order;
        }


    }
}
