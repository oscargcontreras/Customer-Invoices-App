using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories.Filters;

namespace CustomerInvoices_Backend.Domain.Repositories
{
    public interface IInvoicesRepository
    {
        Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Invoice>> GetAll(InvoiceFilters filters, CancellationToken ct = default);
        Task AddAsync(Invoice invoice, CancellationToken ct = default);
        Task<Invoice?> UpdateAsync(Invoice invoice, CancellationToken ct = default);
    }
}
