using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.ProductFilesServices
{
    public interface IProductFileServices :IGenericRepository<ProductFile>
    {
        IEnumerable<ProductFileViewModel> GetAllFiles();
        Task<IEnumerable<ProductFileViewModel>> GetFilesByProuctId(long ProductId);
        ProductFileViewModel GetFileById(long Id);
        Task<long> AddProductFiles(ProductFileViewModel file , IFormFile Pfile);
        Task EditProductFile(ProductFileViewModel file);
        Task DeleteFile(long Id);
        Task<IEnumerable<ProductFileViewModel>> GetFileByTitle(string? title);
    }
}
