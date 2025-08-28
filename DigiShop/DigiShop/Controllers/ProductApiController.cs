using AutoMapper;
using DigiShop.Core.Services.Products.DiscountCodesServices;
using DigiShop.Core.Services.Products.ProductsServices;
using DigiShop.Core.Services.Products.UsedDiscountCodesSerVices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Core.ViewModels.UsersViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigiShop.Controllers
{
    #region product
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IProductServices _productservice;
        public ProductApiController(IMapper mapper , IProductServices productservice)
        {
            _mapper = mapper;
            _productservice = productservice;
        }

        public List<ProductViewModel> productViewModel { get; set; }

        [HttpGet]
        public List<ProductViewModel> GetAllProduct()
        {
            productViewModel = _productservice.GetAllProducts().ToList();
            return productViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<ProductViewModel> GetProductById(long id)
        {
            var product = _productservice.GetProductById(id);
            if(product == null)
                return NotFound();
            else
                return Ok(product);
        }

        [HttpPost("AddProduct")]
        public async Task<long> AddProduct([FromQuery] ProductViewModel product)
        {
           return await _productservice.AddProduct(product);
        }


        [HttpPut("EditProduct")]
        public async Task<IActionResult> EditProduct([FromQuery] ProductViewModel product , long id)
        {
            var exisProduct = _productservice.GetProductById(id);
            if(exisProduct == null)
            {
                return NotFound("product dosnt exist!");
            }

            exisProduct.Title = product.Title;
            exisProduct.Price = product.Price;
            exisProduct.Description = product.Description;
            exisProduct.IsFree = product.IsFree;

            await _productservice.EditProduct(exisProduct);
            return Ok();
        }

        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct(long id)
        {
            var product = _productservice.GetProductById(id);

            if (product == null)
            {
                return NotFound(new { message = "Product is Not found !" });
            }

            await _productservice.DeleteProduct(id);

            return Ok();
        }


        [HttpGet("GetProductByTitle")]
        public async Task<ActionResult<ProductViewModel>> GetProductByTitle([FromQuery] string productName)
        {
            var product = _productservice.GetProductByTitle(productName);
            if(product == null) 
                return NotFound(new { message = productName });
            else
                return Ok(product);
        }
    }
    #endregion

    #region DiscountCode
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountCodeApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IDiscountCodeServices _discountCodeService;

        public DiscountCodeApiController(IMapper mapper , IDiscountCodeServices discountCodeService)
        {
            _mapper = mapper;
            _discountCodeService = discountCodeService;
        }

        public List<DiscountCodeViewModel> discountViewModel { get; set; }


        [HttpGet]
        public List<DiscountCodeViewModel> GetAllCodes()
        {
            discountViewModel = _discountCodeService.GetAllCodes().ToList();
            return discountViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<DiscountCodeViewModel> GetCodeById(long id)
        {
            var code = _discountCodeService.GetDiscountCodeById(id);
            if (code == null)
                return NotFound();
            else
                return Ok();
        }

        [HttpGet("GetDiscountCodeByCode")]
        public async Task<ActionResult<DiscountCodeViewModel>> GetDiscountCodeByCode([FromQuery]string code)
        {
            var discount = _discountCodeService.GetDiscountcodeByCode(code);
            if (discount == null)
                return NotFound();
            else
                return Ok();
        }

        [HttpGet("CheckDiscountCode")]
        public async Task<IActionResult> CheckDiscountCode([FromQuery] string code, [FromQuery] long userId)
        {
            if (string.IsNullOrWhiteSpace(code) || userId <= 0)
            {
                return BadRequest("Discount code is invalid!");
            }

            var isValid = await _discountCodeService.IsValidAsync(code, userId);

            if (!isValid)
            {
                return Ok(new
                {
                    Success = false,
                    Message = "Discount code is invalid!"
                });
            }

            return Ok(new
            {
                Success = true,
                Message = "Discount code is invalid!"
            });
        }


        [HttpPost("AddDiscountCode")]
        public async Task<long> AddDiscountCode(DiscountCodeViewModel code)
        {
            return await _discountCodeService.AddDiscountCode(code);
        }

        [HttpPut("EditDiscountCode")]
        public async Task<IActionResult> EditDiscountCode(DiscountCodeViewModel code , long id)
        {
            var existCode = _discountCodeService.GetDiscountCodeById(id);
            if (existCode == null)
                return NotFound("Discount code dosent exist");

            existCode.Code = code.Code;
            existCode.MaxUsedCount = code.MaxUsedCount;
            existCode.Percent = code.Percent;
            existCode.ExpireDate = code.ExpireDate;

            await _discountCodeService.EditDiscountCode(existCode);
            return Ok();
        }


        [HttpDelete("DeleteCode")]
        public async Task<IActionResult> DeleteCode(long id)
        {
            var code = _discountCodeService.GetDiscountCodeById(id);

            if (code == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _discountCodeService.DeleteCode(id);

            return Ok();
        }
    }

    #endregion

    #region UsedDiscountCode
    [Route("api/[controller]")]
    [ApiController]
    public class UsedDiscountCodeApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IUsedDiscountCodeServices _usedCodeServices;

        public UsedDiscountCodeApiController(IMapper mapper , IUsedDiscountCodeServices usedCodeServices)
        {
            _mapper = mapper;
            _usedCodeServices = usedCodeServices;
        }

        [HttpGet("GetAllUsedCodesByUserId/{userId}")]
        public ActionResult<IEnumerable<UsedDiscountCodeViewModel>> GetAllUsedCodesByUserId(long userId)
        {
            
            var usedCodes = _usedCodeServices.GetAllByUserId(userId);

            if (usedCodes == null || !usedCodes.Any())
                return NotFound("not found any discount code for this user");

            return Ok(usedCodes);
        }

        [HttpGet("GetAllUsedCodesByCodeId/{codeId}")]
        public ActionResult<IEnumerable<UsedDiscountCodeViewModel>> GetAllUsedCodesByCodeId(long codeId)
        {

            var usedCodes = _usedCodeServices.GetAllByCodeId(codeId);

            if (usedCodes == null || !usedCodes.Any())
                return NotFound("not found any discount code for this Code");

            return Ok(usedCodes);
        }


        [HttpDelete("DeleteUsedCode")]
        public async Task<IActionResult> DeleteUsedCode(long id)
        {
            var code = _usedCodeServices.DeleteCode(id);

            if (code == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _usedCodeServices.DeleteCode(id);

            return Ok();
        }
    }
    #endregion
}
