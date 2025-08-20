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

namespace DigiShop.Core.Services.Sale.CartsServices
{
    public class CartServices : GenericRepository<Cart>, ICartServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public CartServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddCart(CartViewModel cart)
        {
            var ca = _mapper.Map<CartViewModel ,Cart>(cart);
            await AddEntity(ca);
            await SaveChanges();
            return ca.Id;
        }

        public async Task DeleteCart(long id)
        {
            var cart = GetCartById(id);
            var ca = _mapper.Map<Cart>(cart);

            ca.IsDeleted = true;
            EditEntity(ca);
            await SaveChanges();
        }

        public async Task EditCart(CartViewModel cart)
        {
            var ca = _mapper.Map<CartViewModel , Cart>(cart);

            EditEntity(ca);
            await SaveChanges();
        }

        public async Task<CartViewModel> GetActivCartByUSerId(long userId)
        {
            var cart = _mapper.Map<Cart, CartViewModel>(GetAll().FirstOrDefault(c => c.UserId == userId));
            return cart;
        }

        public IEnumerable<CartViewModel> GetAllCarts()
        {
            var cart = _mapper.Map<IEnumerable<Cart>, IEnumerable<CartViewModel>>(GetAll());
            return cart;
        }

        public CartViewModel GetCartById(long id)
        {
            var cart = _mapper.Map<Cart , CartViewModel>(GetEntityById(id));
            return cart;
        }
    }
}
