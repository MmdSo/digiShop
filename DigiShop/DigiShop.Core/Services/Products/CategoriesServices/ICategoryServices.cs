using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.CategoriesServices
{
    public interface ICategoryServices : IGenericRepository<Category> 
    {
        IEnumerable<CategoryViewModel> GetAllICategories();
        Task<CategoryViewModel> GetCategoriesByIdAsync(long? id);
        CategoryViewModel GetCategoriesById(long? id);
        Task<long> AddCategories(CategoryViewModel category, IFormFile CImg);
        Task EditCategories(CategoryViewModel category, IFormFile CImg);
        Task DeleteCategories(long categoryId);
    }
}
