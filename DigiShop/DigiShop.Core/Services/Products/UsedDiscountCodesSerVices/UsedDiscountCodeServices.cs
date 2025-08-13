using AutoMapper;
using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.UsedDiscountCodesSerVices
{
    public class UsedDiscountCodeServices : GenericRepository<UsedDiscountCode>, IUsedDiscountCodeServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public UsedDiscountCodeServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task DeleteCode(long Id)
        {
            var code = _context.UsedDiscountCode.SingleOrDefault(u => u.Id == Id);

            code.IsDeleted = true;

            EditEntity(code);
            await SaveChanges();
        }

        public IEnumerable<UsedDiscountCodeViewModel> GetAllByCodeId(long CodeId)
        {
            var code = _mapper.Map<IEnumerable<UsedDiscountCode> , IEnumerable<UsedDiscountCodeViewModel>>(GetAll().Where(c => c.CodeId == CodeId));
            return code;
        }

        public IEnumerable<UsedDiscountCodeViewModel> GetAllByUserId(long UserId)
        {
            var code = _mapper.Map<IEnumerable<UsedDiscountCode>, IEnumerable<UsedDiscountCodeViewModel>>(GetAll().Where(c => c.UserId == UserId));
            return code;
        }
    }
}
