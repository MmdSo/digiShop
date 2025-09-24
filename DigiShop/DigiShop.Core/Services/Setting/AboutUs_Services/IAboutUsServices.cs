using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Setting;
using Microsoft.AspNetCore.Http;

namespace DigiShop.Core.Services.Setting.ContactsServices
{
    public interface IAboutUsServices : IGenericRepository<AboutUs>
    {
        IEnumerable<AboutUsViewModel> GetAllInfos();
        Task<long> AddInfo(AboutUsViewModel info , IFormFile userImage);
        Task<AboutUsViewModel> GetInfoById(long Id);
        Task EditInfo(AboutUsViewModel info , IFormFile userImage);
        Task DeleteInfo(long id);
    }
}
