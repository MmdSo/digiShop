using AutoMapper;
using DigiShop.Core.Services.Products.DiscountCodesServices;
using DigiShop.Core.Services.Products.OrderItemsServices;
using DigiShop.Core.Services.Sale.InvoicesServices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Core.ViewModels.SaleViewModel;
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
        private readonly IInvoiceServices _invoiceService;
        private readonly IDiscountCodeServices _discountService;
        public OrderServices(AppDbContext context , IMapper mapper , IOrderItemServices orderServices , IInvoiceServices invoiceService
            , IDiscountCodeServices discountService) : base(context)
        {
            _context = context;
            _mapper = mapper;
            _orderServices = orderServices;
            _invoiceService = invoiceService;
            _discountService = discountService;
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

            var existingItem = _context.OrderItems.FirstOrDefault(i => i.OrderId == order.Id && i.ProductId == item.ProductId);

            if (existingItem == null)
            {
                var newItem = new OrderItems
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    ProductName = product.Title,
                    Price = product.Price,
                    TotalPrice = product.Price
                };

                 _context.OrderItems.Add(newItem);
            }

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
            return _context.Order.Include(o => o.Items).FirstOrDefault(o => o.UserId == userId && !o.IsPaid && !o.IsDeleted);
        }


        public async Task<Order> CreateOrder(long userId)
        {
            var order = new Order
            {
                UserId = userId,
                TotalPrice = 0,
                IsPaid = false,
                IsDeleted = false
            };
            await AddEntity(order);
            await SaveChanges();
            return order;
        }


        public async Task<bool> MarkOrderAsPaid(long OrderId  , string? DiscountCode)
        {
            var order = _context.Order.Include(o => o.Items).FirstOrDefault(o => o.Id == OrderId);

            if (order == null || order.IsPaid) return false;

            //when bank is ready we should call bak service here than if statment should be true
            order.IsPaid = true;


            EditEntity(order);
            await SaveChanges();

            decimal DiscountPercent = 0;

            if (!string.IsNullOrEmpty(DiscountCode))
            {
                var code = await _discountService.GetDiscountcodeByCode(DiscountCode);
                if(code != null)
                {
                    DiscountPercent = code.Percent;
                }
            }
            

                var invoice = new InvoiceViewModel
                {
                    OrderId = OrderId,
                    UserId = order.UserId,
                    SubTotal = order.TotalPrice ,
                    Discount = DiscountPercent,
                    TotalAmount =order.TotalPrice - (order.TotalPrice *(DiscountPercent / 100)),
                    InvoiceNumber = Convert.ToString(order.Id)
                };

                await _invoiceService.AddInvoice(invoice);

            return true;
        }

        
    }
}
