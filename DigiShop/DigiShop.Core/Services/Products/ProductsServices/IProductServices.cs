using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.ProductsServices
{
    public interface IProductServices : IGenericRepository<Product>
    {
        IEnumerable<ProductViewModel> GetAllProducts();
        ProductViewModel GetProductById(long Id);
        Task<long> AddProduct(ProductViewModel product , IFormFile productImage);
        Task EditProduct(ProductViewModel product, IFormFile productImage);
        Task DeleteProduct(long id);
        Task<IEnumerable<ProductViewModel>> GetProductByTitle(string? title);
        List<ProductViewModel> GetProductByCategoryId(long categoryId);
    }
}
