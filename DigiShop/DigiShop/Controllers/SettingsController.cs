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

    #region Contacts
    [Route("api/[controller]")]
    [ApiController]
    public class ContactApiController : ControllerBase
    {
        private IMapper _mapper;
        private IContactServices _contactServices;
        public ContactApiController(IContactServices contactServices, IMapper mapper)
        {
            _contactServices = contactServices;
            _mapper = mapper;
        }

        public List<ContactsViewModel> ContactList { get; set; }

        [HttpGet]
        public List<ContactsViewModel> GetContact()
        {
            ContactList = _contactServices.GetAllContects().ToList();
            return ContactList;
        }

        [HttpGet("{id}")]
        public ActionResult<ContactsViewModel> GetContectById(long id)
        {
            var contect = _contactServices.GetContectById(id);
            if (contect == null)
                return NotFound(contect);
            else
                return Ok(contect);
        }

        [HttpPost]
        public long AddContectFromApi(long id)
        {
            return id;
        }

        [HttpPost("AddContectFromApiBody")]
        public async Task<ContactsViewModel> AddContectFromApiBody(ContactsViewModel Contect)
        {

            return await _contactServices.AddContect(Contect);
        }

        [HttpPost("AddContectFromApiQuery")]
        public async Task<ContactsViewModel> AddContectFromApiQuery([FromQuery] ContactsViewModel Contect)
        {

            return await _contactServices.AddContect(Contect);
        }

        [HttpPut("EditContectFromApi")]
        public async Task<IActionResult> EditContectFromApi(ContactsViewModel Contect)
        {
            var existContect = _contactServices.GetAllContects().FirstOrDefault();

            await _contactServices.EditContect(existContect);

            return Ok();
        }
    }
    #endregion
}
