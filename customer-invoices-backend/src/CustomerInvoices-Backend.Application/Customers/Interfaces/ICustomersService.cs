using CustomerInvoices_Backend.Domain.Entities;

namespace CustomerInvoices_Backend.Application.Customers.Interfaces
{
    public interface ICustomersService
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Customer>> GetAllAsync(CancellationToken ct = default);
        Task<Customer> CreateAsync(string name, string email, CancellationToken ct = default);
        Task<Customer?> UpdateAsync(Guid id, string name, string email, CancellationToken ct = default);
    }
}
