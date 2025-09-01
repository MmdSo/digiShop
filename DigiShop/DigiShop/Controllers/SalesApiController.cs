using DigiShop.Core.Services.Sale.CartItemsServices;
using DigiShop.Core.ViewModels.SaleViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigiShop.Controllers
{
    #region CartItem
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemApiController : ControllerBase
    {
        private readonly ICartItemServices _cartItemService;

        public CartItemApiController(ICartItemServices cartItemService)
        {
            _cartItemService = cartItemService;
        }

        public List<CartItemViewModel> itemViewModel { get; set; }


        [HttpGet]
        public List<CartItemViewModel> GetAllItems()
        {
            itemViewModel = _cartItemService.GetAllItems().ToList();
            return itemViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<CartItemViewModel> GetItemById(long id)
        {
            var item = _cartItemService.GetItemById(id);
            if (item == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpGet("GetItemsByCartId")]
        public async Task<ActionResult<CartItemViewModel>> GetItemsByCartId([FromQuery]long cartId)
        {
            var item = _cartItemService.GetItemsByCartId(cartId);
            if (item == null)
                return NotFound();
            else
                return Ok();
        }


        [HttpPost("AddItems")]
        public async Task<long> AddItems([FromQuery] CartItemViewModel item)
        {
            return await _cartItemService.AddCartItem(item);
        }


        [HttpPut("EditItems")]
        public async Task<IActionResult> EditItems(long id ,[FromQuery] CartItemViewModel item)
        {
            var existItem = _cartItemService.GetItemById(id);
            if (existItem == null) return NotFound();

            existItem.Quantity = item.Quantity;
            existItem.TotalPrice = item.TotalPrice;

            await _cartItemService.EditItems(existItem);
            return Ok();
        }


        [HttpDelete("DeleteItems")]
        public async Task<IActionResult> DeleteItems([FromQuery]long id)
        {
            var items = _cartItemService.GetItemById(id);
            if(items == null) return NotFound(new { message = "Not found !" });

            await _cartItemService.DeleteItem(id);
            return Ok();

        }


        [HttpGet("GetItemByCartAndProduct")]
        public async Task<ActionResult<CartItemViewModel>> GetItemByCartAndProduct([FromQuery] long cartId, long productId)
        {
            var item = await _cartItemService.GetItemsByCartAndProductId(cartId, productId);

            if (item == null)
                return NotFound("any item dosnt found");

            return Ok(item);
        }


        [HttpPut("EditCartItemQuantity")]
        public async Task<IActionResult> EditCartItemQuantity([FromQuery] long itemId, [FromBody] int quantity)
        {
            if (quantity <= 0)
                return BadRequest("quantity should bigger than 0");

            await _cartItemService.EditQuantity(itemId, quantity);

            return Ok();
        }


        [HttpGet("GetCartTotal")]
        public async Task<IActionResult> GetCartTotal([FromQuery] long cartId)
        {
            var total = await Task.FromResult(_cartItemService.GetCartTotal(cartId));

            return Ok(new
            {
                CartId = cartId,
                TotalPrice = total
            });
        }
    }
    #endregion
}
