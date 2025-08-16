using AutoMapper;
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
        public OrderServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task AddItemToOrder(OrderItemViewModel order, long OrderId)
        {
            throw new NotImplementedException();
        }

        public Task<long> AddOrder(OrderViewModel order)
        {
            throw new NotImplementedException();
        }

        public Task DeleteOrder(long Id)
        {
            throw new NotImplementedException();
        }

        public Task EditOrder(OrderViewModel order)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<OrderViewModel> GetAllOrders()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OrderViewModel>> GetAllOrdersByUserId(long UserId)
        {
            throw new NotImplementedException();
        }

        public OrderViewModel GetOrderById(long Id)
        {
            throw new NotImplementedException();
        }

        public Task RemoveItemInOrder(long orderId, long itemId)
        {
            throw new NotImplementedException();
        }
    }
}
