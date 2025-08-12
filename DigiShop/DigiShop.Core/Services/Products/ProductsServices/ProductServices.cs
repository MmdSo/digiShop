using AutoMapper;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.ProductsServices
{
    public class ProductServices : GenericRepository<Product>, IProductServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public ProductServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddProduct(ProductViewModel product)
        {
            var pro = _mapper.Map<ProductViewModel , Product>(product);
            await AddEntity(pro);
            await SaveChanges();
            return pro.Id;
        }

        public async Task DeleteProduct(long id)
        {
            ProductViewModel product = GetProductById(id);
            
            var pro = _mapper.Map<ProductViewModel , Product>(product);
            pro.IsDeleted = true;

            EditEntity(pro);
            await SaveChanges();
        }

        public async Task EditProduct(ProductViewModel product)
        {
            var pro = _mapper.Map<ProductViewModel , Product>(product);
            EditEntity(pro);
            await SaveChanges();
        }

        public IEnumerable<ProductViewModel> GetAllProducts()
        {
            var product = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductViewModel>>(GetAll());
            return product;
        }

        public ProductViewModel GetProductById(long Id)
        {
            var pro = _mapper.Map<Product , ProductViewModel>(GetEntityById(Id));
            return pro;
        }

        public async Task<IEnumerable<ProductViewModel>> GetProductByTitle(string? title)
        {
            var pro = GetAllProducts().Where(p => p.Title.ToLower().Contains(title.ToLower()));
            return pro;
        }
    }
}
