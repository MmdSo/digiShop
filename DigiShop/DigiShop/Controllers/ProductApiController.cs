using AutoMapper;
using DigiShop.Core.Services.Products.DiscountCodesServices;
using DigiShop.Core.Services.Products.DownloadTokensServices;
using DigiShop.Core.Services.Products.OrderItemsServices;
using DigiShop.Core.Services.Products.OrdersServices;
using DigiShop.Core.Services.Products.ProductFilesServices;
using DigiShop.Core.Services.Products.ProductsServices;
using DigiShop.Core.Services.Products.ReviewsServices;
using DigiShop.Core.Services.Products.UsedDiscountCodesSerVices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Context;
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
        public async Task<long> AddDiscountCode([FromQuery] DiscountCodeViewModel code)
        {
            return await _discountCodeService.AddDiscountCode(code);
        }

        [HttpPut("EditDiscountCode")]
        public async Task<IActionResult> EditDiscountCode([FromQuery] DiscountCodeViewModel code , long id)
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
        public async Task<IActionResult> DeleteCode([FromQuery] long id)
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
        public ActionResult<IEnumerable<UsedDiscountCodeViewModel>> GetAllUsedCodesByUserId([FromQuery]long userId)
        {
            
            var usedCodes = _usedCodeServices.GetAllByUserId(userId);

            if (usedCodes == null || !usedCodes.Any())
                return NotFound("not found any discount code for this user");

            return Ok(usedCodes);
        }

        [HttpGet("GetAllUsedCodesByCodeId/{codeId}")]
        public ActionResult<IEnumerable<UsedDiscountCodeViewModel>> GetAllUsedCodesByCodeId([FromQuery] long codeId)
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

    #region DownloadToken
    [Route("api/[controller]")]
    [ApiController]
    public class DownloadTokenApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IDownloadTokenServices _downloadTokenService;

        public DownloadTokenApiController(IMapper mapper , IDownloadTokenServices downloadTokenService)
        {
            _mapper = mapper;
            _downloadTokenService = downloadTokenService;
        }

        public List<DownloadTokenViewModel> downloadTokenViewModel { get; set; }


        [HttpGet]
        public List<DownloadTokenViewModel> GetAllTokens()
        {
            downloadTokenViewModel = _downloadTokenService.GetAllTokens().ToList();
            return downloadTokenViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<DownloadTokenViewModel> GetTokenById(long id)
        {
            var token = _downloadTokenService.GetTokenById(id);
            if (token == null)
                return NotFound();
            else
                return Ok(token);
        }


        [HttpGet("GetTokenByProductId")]
        public async Task<ActionResult<DownloadTokenViewModel>> GetTokenByProductId([FromQuery] long productId)
        {
            var token = _downloadTokenService.GetTokensByProductId(productId);

            if (token == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpPost("AddDownloadToken")]
        public async Task<long> AddDownloadToken([FromQuery] DownloadTokenViewModel token)
        {
            return await _downloadTokenService.AddTokens(token);
        }


        [HttpPut("EditDownloadToken")]
        public async Task<IActionResult> EditDownloadToken([FromQuery] DownloadTokenViewModel token , long id)
        {
            var existToken = _downloadTokenService.GetTokenById(id);
            if (existToken == null)
                return NotFound("Download token not found!");

            existToken.UserId = token.UserId;
            existToken.IsUsed = token.IsUsed;
            existToken.ProductFileId = token.ProductFileId;
            existToken.Token = token.Token;
            existToken.ExpireAt = token.ExpireAt;


            await _downloadTokenService.EditToken(token);
            return Ok();
        }


        [HttpDelete("DeleteToken")]
        public async Task<IActionResult> DeleteToken(long id)
        {
            var token = _downloadTokenService.GetTokenById(id);
            if (token == null)
                return NotFound(new { message = "Not found !" });

            await _downloadTokenService.DeleteToken(id);
            return Ok();
        }


        [HttpGet("CheckDownloadToken")]
        public async Task<ActionResult<bool>> CheckDownloadToken([FromQuery] string token)
        {
            var tok =await _downloadTokenService.IsValidToken(token);
            if (!tok)
            {
                return NotFound("token is invalid or expired!");
            }

            return Ok();
        }

        [HttpGet("GetTokenByValue")]
        public async Task<ActionResult<DownloadTokenViewModel>> GetTokenByValue([FromQuery] string token)
        {
            var tok = _downloadTokenService.GetTokenByValue(token);
            if(tok == null)
            {
                return NotFound();
            }

            return Ok();
        }


        [HttpPost("InvalidateDownloadToken")]
        public async Task<IActionResult> InvalidateDownloadToken([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
                BadRequest();

            var tok = _downloadTokenService.InvalidateToken(token);

            return Ok(tok);
        }


        [HttpPost("GenerateDownloadToken")]
        public async Task<IActionResult> GenerateDownloadToken([FromQuery] long productId , [FromQuery] long userId)
        {
            var validfor = TimeSpan.FromMinutes(30);

            var token = await _downloadTokenService.GenerateToken(productId, validfor, userId);

            return Ok(new
            {
                Token = token,
                ExpireAt = DateTime.UtcNow.Add(validfor)
            });
        }
    }
    #endregion

    #region OrderItems
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IOrderItemServices _orderItemService;

        public OrderItemsApiController(IMapper mapper , IOrderItemServices orderItemService)
        {
            _mapper = mapper;
            _orderItemService = orderItemService;
        }

        public List<OrderItemViewModel> itemViewModel { get; set; }

        [HttpGet]
        public List<OrderItemViewModel> GetAllItems()
        {
            itemViewModel = _orderItemService.GetAllItems().ToList();
            return itemViewModel;
        }

        [HttpGet("{id}")]
        public ActionResult<OrderItemViewModel> GetItemByid(long id)
        {
            var item = _orderItemService.GetOrderItemById(id);
            if(item == null)
                return NotFound();
            else
                return Ok(item);
        }

        [HttpGet("GetItemsByOrderId")]
        public async Task<IActionResult> GetItemsByOrderId([FromQuery]long orderId)
        {
            var items = _orderItemService.GetItemsByOrderId(orderId);

            if (items == null)
                return NotFound();

            return Ok(items);
        }

        [HttpPost("AddItems")]
        public async Task<long> AddItems([FromQuery]OrderItemViewModel item)
        {
            return await _orderItemService.AddItem(item);
        }

        [HttpPut("EditItems")]
        public async Task<IActionResult> EditItems([FromQuery] OrderItemViewModel item, long id)
        {
            var existItem = _orderItemService.GetOrderItemById(id);
            if (existItem == null)
                return NotFound("item dont exist");

            existItem.OrderId = item.OrderId;
            existItem.Price = item.Price;
            existItem.Quantity = item.Quantity;
            existItem.TotalPrice = item.TotalPrice;
            existItem.ProductId = item.ProductId;

            await _orderItemService.EditItem(existItem);
            return Ok();
        }

        [HttpDelete("DeleteItem")]
        public async Task<IActionResult> DeleteItem(long id)
        {
            var item = _orderItemService.GetOrderItemById(id);

            if (item == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _orderItemService.DeleteItem(id);

            return Ok();
        }
    }
    #endregion

    #region Orders
    [Route("api/[controller]")]
    [ApiController]
    public class OrderApiController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IOrderServices _orderService;
        private readonly AppDbContext _context;

        public OrderApiController(IMapper mapper , IOrderServices orderService , AppDbContext context)
        {
            _mapper = mapper;
            _orderService = orderService;
            _context = context;
        }

        public List<OrderViewModel> orderViewModel { get; set; }

        [HttpGet]
        public List<OrderViewModel> GetAllOrders()
        {
            orderViewModel = _orderService.GetAllOrders().ToList();
            return orderViewModel;
        }

        [HttpGet("{id}")]
        public ActionResult<OrderViewModel> GetOrderById([FromQuery]long id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
                return NotFound();
            else
                return Ok();
        }

        [HttpGet("GetOrdersByUserId")]
        public async Task<IActionResult> GetOrdersByUserId([FromQuery]long userId)
        {
            var order = _orderService.GetAllOrdersByUserId(userId);
            if (order == null)
                return NotFound();
            else
                return Ok();
        }

        [HttpPost("AddOrder")]
        public async Task<long> AddOrder([FromForm] OrderViewModel order)
        {
            return await _orderService.AddOrder(order);
        }

        [HttpPut("EditOrder")]
        public async Task<IActionResult> EditOrder(OrderViewModel order , long id)
        {
            var existOrder = _orderService.GetOrderById(id);
            if (existOrder == null)
                return NotFound("The order not found");

            existOrder.UserId = order.UserId;
            existOrder.TotalPrice = order.TotalPrice;

            await _orderService.EditOrder(existOrder);
            return Ok();
        }

        [HttpDelete("DeleteOrder")]
        public async Task<IActionResult> DeleteOrder(long id)
        {
            var order = _orderService.GetOrderById(id);

            if (order == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _orderService.DeleteOrder(id);

            return Ok();
        }

        [HttpPost("AddItemtoOrder")]
        public async Task<IActionResult> AddItemtoOrder(long orderId , [FromQuery] OrderItemViewModel orderItem)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _orderService.AddItemToOrder(orderItem , orderId);

            return Ok();
        }


        [HttpDelete("RemoveItemFromOrder")]
        public async Task<IActionResult> RemoveItemFromOrder(long orderId , long ItemId)
        {
            var item = _context.OrderItems.FirstOrDefault(o => o.Id == ItemId && o.OrderId == orderId);
            if (item == null)
                return NotFound("Item not Found");

            await _orderService.RemoveItemInOrder(orderId , ItemId);

            return Ok();
        }
    }
    #endregion

    #region productFile
    [Route("api/[controller]")]
    [ApiController]
    public class ProductFileApiController : ControllerBase
    {
        private readonly IProductFileServices _productsService;

        public ProductFileApiController(IProductFileServices productsService)
        {
            _productsService = productsService;
        }

        public List<ProductFileViewModel> productFileViewModels { get; set; }

        [HttpGet]
        public List<ProductFileViewModel> GetAllProductFile()
        {
            productFileViewModels = _productsService.GetAllFiles().ToList();
            return productFileViewModels;
        }

        
        [HttpGet("{id}")]
        public ActionResult<ProductFileViewModel> GetFileById(long id)
        {
            var file = _productsService.GetFileById(id);
            if (file == null)
                return NotFound(file);
            else
                return Ok();
        }


        [HttpGet("GetFileByProductId")]
        public async Task<IActionResult> GetFileByProductId([FromQuery]long productId)
        {
            var file = _productsService.GetFilesByProuctId(productId);
            if (file == null)
                return NotFound(file);
            else
                return Ok();
        }


        [HttpPost("AddProductFile")]
        public async Task<long> AddProductFile([FromQuery]ProductFileViewModel file)
        {
            return await _productsService.AddProductFiles(file);
        }


        [HttpPut("EditProductFile")]
        public async Task<IActionResult> EditProductFile([FromQuery] ProductFileViewModel file , long id)
        {
            var existFile = _productsService.GetFileById(id);
            if (existFile == null) return NotFound();

            existFile.ProductId =  file.ProductId;
            existFile.Format = file.Format;
            existFile.FileName = file.FileName;

            await _productsService.EditProductFile(existFile);
            return Ok();
        }


        [HttpDelete("DeleteFile")]
        public async Task<IActionResult> DeleteFile(long id)
        {
            var file = _productsService.GetFileById(id);

            if (file == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _productsService.DeleteFile(id);

            return Ok();
        }
    }

    #endregion

    #region Review
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewApiController : ControllerBase
    {
        private readonly IReviewServices _reviewService;
        private readonly IMapper _mapper;

        public ReviewApiController(IMapper mapper ,IReviewServices reviewService)
        {
            _reviewService = reviewService;
            _mapper = mapper;
        }

        public List<ReviewViewModel> reviewViewModel { get; set; }


        [HttpGet]
        public List<ReviewViewModel> GetAllReviews()
        {
            reviewViewModel = _reviewService.GetAllReviews().ToList();
            return reviewViewModel;
        }


        [HttpGet("GetReviewByProductId")]
        public async Task<IActionResult> GetReviewByProductId([FromQuery]long productId)
        {
            var review = _reviewService.GetReviewsByProductId(productId);
            if (review == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpGet("GetReviewByUserId")]
        public async Task<IActionResult> GetReviewByUserId([FromQuery]long userId)
        {
            var review = _reviewService.GetReviewsByUserId(userId);
            if (review == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpGet("GetAverageRating")]
        public ActionResult<double> GetAverageRating([FromQuery] long productId)
        {
            var rating = _reviewService.GetAvarageRating(productId);

            return Ok(rating);
        }

        [HttpGet("{id}")]
        public ActionResult<ReviewViewModel> GetReviewById(long id)
        {
            var review = _reviewService.GetReviewById(id);
            if (review == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpPost("AddReview")]
        public async Task<long> AddReview([FromQuery]ReviewViewModel review)
        {
            return await _reviewService.AddReviews(review);
        }


        [HttpPut("EditReview")]
        public async Task<IActionResult> EditReview([FromQuery] ReviewViewModel review , long id)
        {
            var existReview = _reviewService.GetEntityById(id);
            if (existReview == null) return NotFound();

            existReview.Comment = review.Comment;
            existReview.IsApproved = review.IsApproved;

            var rev = _mapper.Map<ReviewViewModel>(existReview);
            await _reviewService.EditReview(rev);

            return Ok(rev);
        }


        [HttpDelete("DeleteReview")]
        public async Task<IActionResult> DeleteReview([FromQuery]long id)
        {
            var review = _reviewService.GetReviewById(id);

            if (review == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _reviewService.DeleteReview(id);

            return Ok();
        }
    }
    #endregion
}
