using DigiShop.Core.Services.Sale.InvoicesServices;
using DigiShop.Core.ViewModels.SaleViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DigiShop.Controllers
{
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
