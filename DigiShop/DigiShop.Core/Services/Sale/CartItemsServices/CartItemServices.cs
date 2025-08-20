using AutoMapper;
using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Sale.CartItemsServices
{
    public class CartItemServices : GenericRepository<CartItems>, ICartItemServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public CartItemServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddCartItem(CartItemViewModel item)
        {
            var it = _mapper.Map<CartItemViewModel , CartItems>(item);
            await AddEntity(it);
            await SaveChanges();
            return it.Id;
        }

        public async Task DeleteItem(long Id)
        {
            var item = GetItemById(Id);
            var it =_mapper.Map<CartItems>(item);
            it.IsDeleted = true;

            EditEntity(it);
            await SaveChanges();
        }

        public async Task EditItems(CartItemViewModel item)
        {
            var it = _mapper.Map<CartItemViewModel, CartItems>(item);
            EditEntity(it);
            await SaveChanges();
        }

        public async Task EditQuantity(long ItemId, int quantity)
        {
            var item =  GetItemById(ItemId);
            if (item != null)
            {
                item.Quantity = quantity;
                var it = _mapper.Map<CartItems>(item);

                EditEntity(it);
                await SaveChanges();
            }
        }

        public IEnumerable<CartItemViewModel> GetAllItems()
        {
            var items = _mapper.Map<IEnumerable<CartItems>, IEnumerable<CartItemViewModel>>(GetAll());
            return items;
        }

        public async Task<decimal> GetCartTotal(long cartId)
        {
            var items =  GetAll().Where(i => i.CartId == cartId).ToList();

            return items.Sum(i => i.TotalPrice * i.Quantity);
        }

        public CartItemViewModel GetItemById(long Id)
        {
            var item = _mapper.Map<CartItems , CartItemViewModel>(GetEntityById(Id));
            return item;
        }

        public async Task<CartItemViewModel> GetItemsByCartAndProductId(long cartId, long productId)
        {
            var item = _mapper.Map<CartItems , CartItemViewModel>(GetAll().FirstOrDefault(i => i.CartId == cartId && i.ProductId == productId));
            return item;
        }

        public async Task<IEnumerable<CartItemViewModel>> GetItemsByCartId(long CartId)
        {
            var items = _mapper.Map<IEnumerable<CartItems>, IEnumerable<CartItemViewModel>>(GetAll().Where(i => i.CartId == CartId));
            return items;
        }
    }
}
