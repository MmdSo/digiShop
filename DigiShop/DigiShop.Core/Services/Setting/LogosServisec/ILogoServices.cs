using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Setting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Setting.LogosServisec
{
    public interface ILogoServices : IGenericRepository<Logo>
    {
        IEnumerable<LogoViewModel> GetAllLogo();
        Task<LogoViewModel> AddLogo(LogoViewModel logo, IFormFile logoImg);
        Task<LogoViewModel> GetLogoById(long Id);
        Task EditLogo(LogoViewModel logo, IFormFile logoImg);
    }
}
