using DigiShop.Core.Services.Sale.CartItemsServices;
using DigiShop.Core.Services.Sale.CartsServices;
using DigiShop.Core.Services.Sale.InvoicesServices;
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

    #region cart
    [Route("api/[controller]")]
    [ApiController]
    public class CartApiController : ControllerBase
    {
        private readonly ICartServices _cartService;

        public CartApiController(ICartServices cartService)
        {
            _cartService = cartService;
        }


        public List<CartViewModel> cartViewModel { get; set; }

        [HttpGet]
        public List<CartViewModel> GetAllCarts()
        {
            cartViewModel = _cartService.GetAllCarts().ToList();
            return cartViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<CartViewModel> GetCartById(long id)
        {
            var cart = _cartService.GetCartById(id);
            if (cart == null)
                return NotFound();
            else
                return Ok(cart);
        }


        [HttpGet("GetActivCartByUserId")]
        public async Task<IActionResult> GetActivCartByUserId([FromQuery]long userId)
        {
            var cart = _cartService.GetActivCartByUSerId(userId);
            if (cart == null)
                return NotFound();
            else
                return Ok(cart);
        }


        [HttpPost("AddCart")]
        public async Task<long> AddCart([FromQuery]CartViewModel cart)
        {
            return await _cartService.AddCart(cart);
        }



        [HttpPut("EditCart0")]
        public async Task<IActionResult> EditCart([FromQuery] CartViewModel cart , long id)
        {
            var existCart = _cartService.GetCartById(id);
            if(existCart ==null) return NotFound();

            existCart.UserId = cart.UserId;

            await _cartService.EditCart(existCart);
            return Ok(existCart);
        }


        [HttpDelete("DeleteCart")]
        public async Task<IActionResult> DeleteCart(long id)
        {
            var cart = _cartService.GetCartById(id);
            if (cart == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _cartService.DeleteCart(id);
            return Ok();
        }
    }
    #endregion

    #region Invoice
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceApiController : ControllerBase
    {
        private readonly IInvoiceServices _invoiceService;

        public InvoiceApiController(IInvoiceServices invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public List<InvoiceViewModel> invoiceViewModel { get; set; }

        [HttpGet]
        public List<InvoiceViewModel> GetAllInvoices()
        {
            invoiceViewModel = _invoiceService.GetAllInvoices().ToList();
            return invoiceViewModel;
        }


        [HttpGet("{id}")]
        public ActionResult<InvoiceViewModel> GetInvoiceById(long id)
        {
            var invoice = _invoiceService.GetInvoiceById(id);
            if (invoice == null)
                return NotFound();
            else
                return Ok(invoice);
        }

        [HttpGet("GetInvoiceByOrderId")]
        public async Task<IActionResult> GetInvoiceByOrderId([FromQuery]long orderId)
        {
            var invoice = _invoiceService.GetInvoiceByOrderId(orderId);

            if (invoice == null)
                return NotFound();
            else
                return Ok();
        }

        [HttpPost("AddInvoice")]
        public async Task<long> AddInvoice(InvoiceViewModel invoice)
        {
            return await _invoiceService.AddInvoice(invoice);
        }


        [HttpPut("EditInvoice")]
        public async Task<IActionResult> EditInvoice([FromQuery]InvoiceViewModel invoice , long id)
        {
            var existInvoice = _invoiceService.GetInvoiceById(id);
            if (existInvoice == null) return NotFound();

            existInvoice.OrderId = invoice.OrderId;
            existInvoice.TotalAmount = invoice.TotalAmount;
            existInvoice.InvoiceNumber = invoice.InvoiceNumber;

            await _invoiceService.EditInvoice(existInvoice);

            return Ok();
        }


        [HttpDelete("DeleteInvoice")]
        public async Task<IActionResult> DeleteInvoice(long id)
        {
            var invoice = _invoiceService.GetInvoiceById(id);
            if (invoice == null)
            {
                return NotFound(new { message = "Not found !" });
            }

            await _invoiceService.DeleteInvoice(id);
            return Ok();
        }
    }
    #endregion
}
