using AutoMapper;
using DigiShop.Core.Services.Setting.ContactsServices;
using DigiShop.Core.Services.Setting.LogosServisec;
using DigiShop.Core.Tools;
using DigiShop.Core.ViewModels.SetingViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigiShop.Controllers
{
    #region Logo
    [Route("api/[controller]")]
    [ApiController]
    public class LogoController : ControllerBase
    {
        private IMapper _mapper;
        private ILogoServices _logoServices;
        public LogoController(ILogoServices logoServices, IMapper mapper)
        {
            _logoServices = logoServices;
            _mapper = mapper;
        }

        public List<LogoViewModel> logoViewModel { get; set; }

        [HttpGet]
        public List<LogoViewModel> GetLogo()
        {
            logoViewModel = _logoServices.GetAllLogo().ToList();
            return logoViewModel;
        }

        [HttpGet("{id}")]
        public ActionResult<LogoViewModel> GetLogoById(long id)
        {
            var logo = _logoServices.GetLogoById(id);
            if (logo == null)
                return NotFound(logo);
            else
                return Ok(logo);
        }

        [HttpPost]
        public long AddLogoFromApi(long id)
        {
            return id;
        }

        [HttpPost("AddLogoFromApiBody")]
        public async Task<LogoViewModel> AddLogoFromApiBody(LogoViewModel logo, IFormFile logoImg)
        {
            var lo = _mapper.Map<LogoViewModel, LogoViewModel>(logo);

            string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(logoImg.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Logo", fileName);

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await logoImg.CopyToAsync(stream);
            }


            lo.LogoImage = "/Images/" + fileName;

            return await _logoServices.AddLogo(lo, logoImg);
        }

        [HttpPost("AddLogoFromApiQuery")]
        public async Task<LogoViewModel> AddLogoFromApiQuery([FromQuery] LogoViewModel logo, IFormFile logoImg)
        {
            var lo = _mapper.Map<LogoViewModel, LogoViewModel>(logo);

            string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(logoImg.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Logo", fileName);

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await logoImg.CopyToAsync(stream);
            }


            lo.LogoImage = "/Images/Logo" + fileName;

            return await _logoServices.AddLogo(lo, logoImg);
        }

        [HttpPut("EditlogoFromApi")]
        public async Task<IActionResult> EditlogoFromApi([FromForm] LogoViewModel logo, IFormFile logoImg)
        {
            var lo = _logoServices.GetAllLogo().FirstOrDefault();

            string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(logoImg.FileName);
            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images/Logo", fileName);

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await logoImg.CopyToAsync(stream);
            }


            lo.LogoImage = "/Images/Logo/" + fileName;

            await _logoServices.EditLogo(lo, null);

            return Ok();
        }
    }
    #endregion

    #region About Us
    [Route("api/[controller]")]
    [ApiController]
    public class AboutUsApiController : ControllerBase
    {
        private IMapper _mapper;
        private IAboutUsServices _aboutUsServices;
        public AboutUsApiController(IAboutUsServices aboutUsServices, IMapper mapper)
        {
            _aboutUsServices = aboutUsServices;
            _mapper = mapper;
        }

        public List<AboutUsViewModel> aboutUsList { get; set; }

        [HttpGet]
        public List<AboutUsViewModel> GetContact()
        {
            aboutUsList = _aboutUsServices.GetAllInfos().ToList();
            return aboutUsList;
        }

        [HttpGet("{id}")]
        public ActionResult<AboutUsViewModel> GetContectById(long id)
        {
            var us = _aboutUsServices.GetInfoById(id);
            if (us == null)
                return NotFound(us);
            else
                return Ok(us);
        }

        [HttpPost("AddInfoAuotUs")]
        public async Task<long> AddInfoAuotUs([FromQuery]AboutUsViewModel info , IFormFile UserImage)
        {
            if (UserImage == null)
            {
                string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(UserImage.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Images/ProductImage", fileName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await UserImage.CopyToAsync(stream);
                }
            }
            return await _aboutUsServices.AddInfo(info , UserImage);
        }


        [HttpPut("Editinfo")]
        public async Task<IActionResult> Editinfo([FromQuery]AboutUsViewModel info , long Id , IFormFile UserImage)
        {
            var existUser = _aboutUsServices.GetEntityById(Id);
            if (existUser == null)
                return NotFound(" About us information not found");

            if (UserImage == null)
            {
                string fileName = NameGenerator.GenerateUniqCode() + Path.GetExtension(UserImage.FileName);
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Images/ProductImage", fileName);

                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await UserImage.CopyToAsync(stream);
                }
            }

            existUser.Number = info.Number;
            existUser.Email = info.Email;
            existUser.Information = info.Information;

            var inf = _mapper.Map<AboutUsViewModel>(existUser);

            await _aboutUsServices.EditInfo(inf, UserImage);

            return Ok(existUser);
        }


        [HttpDelete("DeleteInfo")]
        public async Task<IActionResult> DeleteInfo(long Id)
        {
            var info = _aboutUsServices.GetInfoById(Id);
            if (info == null)
                return NotFound(new { message = "Product is Not found !" });

            await _aboutUsServices.DeleteInfo(Id);

            return Ok();
        }
    }
    #endregion


}
