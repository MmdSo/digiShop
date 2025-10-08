using AutoMapper;
using DigiShop.Core.Tools;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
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
    public class CategoryServices : GenericRepository<Category> , ICategoryServices
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryServices(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<long> AddCategories(CategoryViewModel category, IFormFile CImg)
        {

            if (CImg != null)
            {
                category.CategoryImage = NameGenerator.GenerateUniqCode() + Path.GetExtension(CImg.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Category", category.CategoryImage);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    CImg.CopyTo(stream);
                }
                Tools.ImageConverter ImgResizer = new Tools.ImageConverter();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Category", category.CategoryImage);
            }

            var ca = _mapper.Map<CategoryViewModel, Category>(category);
            await AddEntity(ca);
            _context.SaveChanges();
            return category.Id;
        }

        public async Task DeleteCategories(long categoeryId)
        {
            CategoryViewModel cat = GetCategoriesById(categoeryId);

            var ca = _mapper.Map<CategoryViewModel, Category>(cat);

            ca.IsDeleted = true;

            EditEntity(ca);
            await SaveChanges();
        }

        public async Task EditCategories(CategoryViewModel catagory, IFormFile CImg)
        {

            if (CImg != null)
            {
                catagory.CategoryImage = NameGenerator.GenerateUniqCode() + Path.GetExtension(CImg.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Category", catagory.CategoryImage);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    CImg.CopyTo(stream);
                }
                Tools.ImageConverter ImgResizer = new Tools.ImageConverter();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images", catagory.CategoryImage);
            }

            var ca = _mapper.Map<CategoryViewModel, Category>(catagory);
            EditEntity(ca);
            await SaveChanges();
        }

        public IEnumerable<CategoryViewModel> GetAllICategories()
        {
            var ca = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryViewModel>>(GetAll());
            return ca;
        }

        public CategoryViewModel GetCategoriesById(long? id)
        {
            var cat = _mapper.Map<Category, CategoryViewModel>(GetEntityById(id));
            return cat;
        }

        public async Task<CategoryViewModel> GetCategoriesByIdAsync(long? id)
        {
            var ca = _mapper.Map<Category, CategoryViewModel>(GetEntityById(id));

            if (string.IsNullOrEmpty(ca.CategoryImage))
                ca.CategoryImage = "";
            return ca;
        }
    }
}
