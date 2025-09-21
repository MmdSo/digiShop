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

namespace DigiShop.Core.Services.Products.OrderItemsServices
{
    public class OrderItemServices : GenericRepository<OrderItems>, IOrderItemServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public OrderItemServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddItem(OrderItemViewModel item)
        {
            var order = _mapper.Map<OrderItemViewModel , OrderItems>(item);

            order.TotalPrice = order.Price;

            await AddEntity(order);
            await SaveChanges();
            return order.Id;
        }

        public async Task DeleteItem(long Id)
        {
            var item = GetOrderItemById(Id);

            var it = _mapper.Map<OrderItems>(item);
            it.IsDeleted = true;

            EditEntity(it);
            await SaveChanges();
        }

        public async Task EditItem(OrderItemViewModel item)
        {
            var it = _mapper.Map<OrderItemViewModel, OrderItems>(item);

            EditEntity(it);
            await SaveChanges();
        }

        public IEnumerable<OrderItemViewModel> GetAllItems()
        {
            var item = _mapper.Map<IEnumerable<OrderItems>, IEnumerable<OrderItemViewModel>>(GetAll());
            return item;
        }

        public async Task<IEnumerable<OrderItemViewModel>> GetItemsByOrderId(long OrderId)
        {
            var item = _mapper.Map<IEnumerable<OrderItems>, IEnumerable<OrderItemViewModel>>(GetAll().Where(i => i.OrderId == OrderId));
            return item;
        }

        public OrderItemViewModel GetOrderItemById(long Id)
        {
            var item = _mapper.Map<OrderItems , OrderItemViewModel>(GetEntityById(Id));
            return item;
        }

        public async Task<decimal> GetCartTotal(long orderId)
        {
            var items = GetAll().Where(i => i.OrderId == orderId).ToList();

            return items.Sum(i => i.TotalPrice );
        }

        public async Task EditQuantity(long ItemId, int quantity)
        {
            var item = GetOrderItemById(ItemId);
            if (item != null)
            {
               
                var it = _mapper.Map<OrderItems>(item);

                EditEntity(it);
                await SaveChanges();
            }
        }
    }
}
