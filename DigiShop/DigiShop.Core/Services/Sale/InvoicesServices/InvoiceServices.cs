using AutoMapper;
using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Repository;
using DigiShop.Data.Sales;

namespace DigiShop.Core.Services.Sale.InvoicesServices
{
    public class InvoiceServices : GenericRepository<Invoice>, IInvoiceServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public InvoiceServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddInvoice(InvoiceViewModel invoice)
        {
            var inv = _mapper.Map<InvoiceViewModel , Invoice>(invoice);
            await AddEntity(inv);
            await SaveChanges();

            return inv.Id;
        }

        public async Task DeleteInvoice(long id)
        {
            var invoice = GetInvoiceById(id);

            var inv = _mapper.Map<Invoice>(invoice);
            inv.IsDeleted = true;

            EditEntity(inv);
            await SaveChanges();
        }

        public async Task EditInvoice(InvoiceViewModel invoice)
        {
            var inv = _mapper.Map<InvoiceViewModel, Invoice>(invoice);

            EditEntity(inv);
            await SaveChanges();
        }

        public IEnumerable<InvoiceViewModel> GetAllInvoices()
        {
            var invoice = _mapper.Map<IEnumerable<Invoice>, IEnumerable<InvoiceViewModel>>(GetAll());
            return invoice;
        }

        public InvoiceViewModel GetInvoiceById(long Id)
        {
            var invoice = _mapper.Map<Invoice , InvoiceViewModel>(GetEntityById(Id));   
            return invoice;
        }

        public async Task<InvoiceViewModel> GetInvoiceByOrderId(long orderId)
        {
            var invoice = _mapper.Map<Invoice, InvoiceViewModel>(GetAll().FirstOrDefault(i => i.OrderId == orderId));
            return invoice;
        }

        public IEnumerable<InvoiceViewModel> GetAllInvoicesByUserId(long userId)
        {
            var invoice = _mapper.Map<IEnumerable<Invoice> , IEnumerable<InvoiceViewModel>>(GetAll().Where(i => i.UserId == userId));
            return invoice;
        }
    }
}
