using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.DownloadTokensServices
{
    public interface IDownloadTokenServices : IGenericRepository<DownloadToken>
    {
        IEnumerable<DownloadTokenViewModel> GetAllTokens();
        Task<IEnumerable<DownloadTokenViewModel>> GetTokensByProductId(long productId);
        DownloadTokenViewModel GetTokenById(long Id);
        Task<long> AddTokens(DownloadTokenViewModel token);
        Task EditToken(DownloadTokenViewModel token);
        Task DeleteToken(long Id);
        Task<bool> IsValidToken(string token);
        Task<DownloadTokenViewModel> GetTokenByValue(string token);
        Task InvalidateToken(string token);
        Task RemoveExpiredTokens();
        Task<string> GenerateToken(long productId, TimeSpan validFor, long userId);
    }
}
