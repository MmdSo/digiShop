using AutoMapper;
using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Setting.ContactsServices
{
    public class ContactServices : GenericRepository<Contacts> , IContactServices
    {
        public readonly AppDbContext _context;
        public readonly IMapper _mapper;

        public ContactServices(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ContactsViewModel> AddContect(ContactsViewModel contect)
        {
            var Co = _mapper.Map<ContactsViewModel, Contacts>(contect);
            await AddEntity(Co);
            await SaveChanges();
            return contect;
        }

        public async Task EditContect(ContactsViewModel contect)
        {
            var Co = _mapper.Map<ContactsViewModel, Contacts>(contect);
            EditEntity(Co);
            await SaveChanges();
        }

        public IEnumerable<ContactsViewModel> GetAllContects()
        {
            var Con = _mapper.Map<IEnumerable<Contacts>, IEnumerable<ContactsViewModel>>(GetAll());
            return Con;
        }

        public async Task<ContactsViewModel> GetContectById(long Id)
        {
            var Co = _mapper.Map<Contacts, ContactsViewModel>(await GetEntityByIdAsync(Id));
            return Co;
        }
    }
}

