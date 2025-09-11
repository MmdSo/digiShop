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

namespace DigiShop.Core.Services.Products.ProductFilesServices
{
    public class ProductFileServices : GenericRepository<ProductFile>, IProductFileServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public ProductFileServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddProductFiles(ProductFileViewModel file, IFormFile Pfile)
        {
            if (Pfile != null)
            {
                file.FileData = NameGenerator.GenerateUniqCode() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "ProductFiles", file.FileData);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    Pfile.CopyTo(stream);
                }
            }

            var pFile = _mapper.Map<ProductFileViewModel , ProductFile>(file);
            await AddEntity(pFile);
            await SaveChanges();
            return pFile.Id;
        }

        public async Task DeleteFile(long Id)
        {
            var file = GetFileById(Id);

            var fi = _mapper.Map<ProductFile>(file);
            fi.IsDeleted = true;
            EditEntity(fi);
            await SaveChanges();
        }

        public async Task EditProductFile(ProductFileViewModel file)
        {
            var File = _mapper.Map<ProductFileViewModel, ProductFile>(file);
            EditEntity(File);
            await SaveChanges();

        }

        public IEnumerable<ProductFileViewModel> GetAllFiles()
        {
            var file = _mapper.Map<IEnumerable<ProductFile>, IEnumerable<ProductFileViewModel>>(GetAll());
            return file;
        }

        public ProductFileViewModel GetFileById(long Id)
        {
            var file = _mapper.Map<ProductFile , ProductFileViewModel>(GetAll().SingleOrDefault(f=> f.Id == Id));
            return file;
        }

        public async Task<IEnumerable<ProductFileViewModel>> GetFileByTitle(string? title)
        {
            var file = GetAllFiles().Where(p => p.FileName.ToLower().Contains(title.ToLower()));
            return file;
        }

        public async Task<IEnumerable<ProductFileViewModel>> GetFilesByProuctId(long ProductId)
        {
            var file = _mapper.Map<IEnumerable<ProductFile>, IEnumerable<ProductFileViewModel>>(GetAll().Where(f => f.ProductId == ProductId));
            return file;
        }
    }
}
