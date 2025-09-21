using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Data.Repository;
using DigiShop.Data.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Sale.InvoicesServices
{
    public interface IInvoiceServices : IGenericRepository<Invoice>
    {
        IEnumerable<InvoiceViewModel> GetAllInvoices();
        IEnumerable<InvoiceViewModel> GetAllInvoicesByUserId(long userId);
        InvoiceViewModel GetInvoiceById(long Id);
        Task<InvoiceViewModel> GetInvoiceByOrderId(long orderId);
        Task<long> AddInvoice(InvoiceViewModel invoice);
        Task EditInvoice(InvoiceViewModel invoice);
        Task DeleteInvoice(long id);
    }
}
