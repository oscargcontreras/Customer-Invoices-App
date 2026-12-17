using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories.Filters;

namespace CustomerInvoices_Backend.Application.Invoices.Interfaces
{
    public interface IInvoicesService
    {
        Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Invoice>> GetAllAsync(InvoiceFilters filters, CancellationToken ct = default);
        Task<Invoice> CreateAsync(Guid customerId, int totalAmount, string status, CancellationToken ct = default);
        Task<bool> StartProcessingByCustomer(Guid customerId, CancellationToken ct = default);
        Task<int?> InvoiceProcessingByCustomer(Guid customerId, CancellationToken ct = default);
    }
}
