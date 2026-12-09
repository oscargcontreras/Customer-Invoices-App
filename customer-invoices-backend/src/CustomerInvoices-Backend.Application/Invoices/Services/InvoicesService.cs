using CustomerInvoices_Backend.Application.Invoices.Interfaces;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using CustomerInvoices_Backend.Domain.Repositories.Filters;

namespace CustomerInvoices_Backend.Application.Invoices.Services
{
    public class InvoicesService(IInvoicesRepository invoicesRepository) : IInvoicesService
    {
        public Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return invoicesRepository.GetByIdAsync(id, ct);
        }

        public Task<List<Invoice>> GetAllAsync(InvoiceFilters filters, CancellationToken ct = default)
        {
            return invoicesRepository.GetAll(filters, ct);
        }

        public async Task<Invoice> CreateAsync(Guid customerId, int totalAmount, string status, CancellationToken ct = default)
        {
            var invoice = Invoice.Crear(status, totalAmount, customerId);

            await invoicesRepository.AddAsync(invoice, ct);

            return invoice;
        }
    }
}
