using AutoMapper;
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

namespace DigiShop.Core.Services.Products.DiscountCodesServices
{
    public class DiscountCodeServices : GenericRepository<DiscountCode>, IDiscountCodeServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public DiscountCodeServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddDiscountCode(DiscountCodeViewModel code)
        {
            var co = _mapper.Map<DiscountCodeViewModel , DiscountCode>(code);
            await AddEntity(co);
            await SaveChanges();
            return co.Id;
        }

        public async Task DeleteCode(long Id)
        {
            DiscountCodeViewModel DisCount =  GetDiscountCodeById(Id);

            var cd = _mapper.Map<DiscountCodeViewModel, DiscountCode>(DisCount);

            cd.IsDeleted = true;

            EditEntity(cd);
            await SaveChanges();
        }

        public async Task EditDiscountCode(DiscountCodeViewModel code)
        {
            var cd = _mapper.Map<DiscountCodeViewModel, DiscountCode>(code);
            EditEntity(cd);
            await SaveChanges();
        }

        public IEnumerable<DiscountCodeViewModel> GetAllCodes()
        {
            var cd = _mapper.Map<IEnumerable<DiscountCode>, IEnumerable<DiscountCodeViewModel>>(GetAll());
            return cd;
        }

        public async Task<DiscountCodeViewModel> GetDiscountcodeByCode(string? code)
        {
            var cd = _mapper.Map<DiscountCode, DiscountCodeViewModel>(GetAll().SingleOrDefault(c => c.Code == code));
            return cd;
        }

        public DiscountCodeViewModel GetDiscountCodeById(long Id)
        {
            var cd = _mapper.Map<DiscountCode, DiscountCodeViewModel>( GetEntityById(Id));
            return cd;
        }

        public async Task<bool> IsValidAsync(string code, long userId)
        {
            var discount = await _context.DiscountCode
           .Include(dc => dc.UsedCodes)
           .FirstOrDefaultAsync(dc => dc.Code == code);

            if (discount == null)
                return false;

            if (discount.ExpireDate < DateTime.UtcNow)
                return false;

            if (discount.UsedCodes.Count >= discount.MaxUsedCount)
                return false;

            if (discount.UsedCodes.Any(u => u.UserId == userId))
                return false;

            return true;
        }
    }
}
