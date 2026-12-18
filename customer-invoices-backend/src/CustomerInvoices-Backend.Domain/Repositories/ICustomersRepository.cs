using CustomerInvoices_Backend.Domain.Entities;

namespace CustomerInvoices_Backend.Domain.Repositories
{
    public interface ICustomersRepository
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Customer>> GetAll(CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken ct = default);
        Task AddAsync(Customer customer, CancellationToken ct = default);
        Task<Customer?> UpdateAsync(Customer customer, CancellationToken ct = default);
    }
}
