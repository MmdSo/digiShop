using AutoMapper;
using DigiShop.Core.Tools;
using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Setting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Setting.ContactsServices
{
    public class AboutUsServices : GenericRepository<AboutUs> , IAboutUsServices
    {
        public readonly AppDbContext _context;
        public readonly IMapper _mapper;

        public AboutUsServices(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<long> AddInfo(AboutUsViewModel info , IFormFile userImage)
        {
            if (userImage != null)
            {
                info.UserImage = NameGenerator.GenerateUniqCode() + Path.GetExtension(userImage.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Images/AboutUs", info.UserImage);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    userImage.CopyTo(stream);
                }
                Tools.ImageConverter ImgResizer = new Tools.ImageConverter();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "Images/AboutUs", userImage.FileName);
            }

            var user = _mapper.Map<AboutUsViewModel , AboutUs>(info);
            AddEntity(user);
            await SaveChanges();

            return user.Id;
        }

        public async Task DeleteInfo(long id)
        {
            var info = GetInfoById(id);

            var us = _mapper.Map<AboutUs>(info);
            us.IsDeleted = true;

            EditEntity(us);
            await SaveChanges();
        }

        public async Task EditInfo(AboutUsViewModel info, IFormFile userImage)
        {

            if (userImage != null)
            {
                info.UserImage = NameGenerator.GenerateUniqCode() + Path.GetExtension(userImage.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Images/AboutUs", info.UserImage);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    userImage.CopyTo(stream);
                }
                Tools.ImageConverter ImgResizer = new Tools.ImageConverter();
                string thumbPath = Path.Combine(Directory.GetCurrentDirectory(), "Images/AboutUs", userImage.FileName);
            }

            var us = _mapper.Map<AboutUsViewModel, AboutUs>(info);

            EditEntity(us);
            await SaveChanges();
        }

        public IEnumerable<AboutUsViewModel> GetAllInfos()
        {
            var info = _mapper.Map<IEnumerable<AboutUs>, IEnumerable<AboutUsViewModel>>(GetAll());
            return info;
        }

        public async Task<AboutUsViewModel> GetInfoById(long Id)
        {
            var info = _mapper.Map<AboutUs , AboutUsViewModel>(GetEntityById(Id));
            return info;
        }
    }
}

