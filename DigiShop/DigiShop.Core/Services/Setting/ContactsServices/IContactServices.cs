using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Setting.ContactsServices
{
    public interface IContactServices : IGenericRepository<Contacts>
    {
        IEnumerable<ContactsViewModel> GetAllContects();
        Task<ContactsViewModel> AddContect(ContactsViewModel contect);
        Task<ContactsViewModel> GetContectById(long Id);
        Task EditContect(ContactsViewModel contect);
    }
}
