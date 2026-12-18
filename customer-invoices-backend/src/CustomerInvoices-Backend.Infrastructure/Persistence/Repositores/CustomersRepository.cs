using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using MongoDB.Driver;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Repositores
{
    public class CustomersRepository(MongoDbContext context) : ICustomersRepository
    {
        private readonly IMongoCollection<Customer> _customers = context.Customers;

        public Task AddAsync(Customer customer, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(customer);

            return _customers.InsertOneAsync(customer, cancellationToken: ct);
        }

        public async Task<List<Customer>> GetAll(CancellationToken ct = default)
        {
            return await _customers
                .Find(FilterDefinition<Customer>.Empty)
                .SortByDescending(c => c.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _customers
                .Find(i => i.Id == id)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim().ToLower();

            return await _customers
                .Find(c => c.Email.ToLower() == normalizedEmail && c.Id != excludeId)
                .AnyAsync(ct);
        }

        public async Task<Customer?> UpdateAsync(Customer customer, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(customer);

            return await _customers.FindOneAndReplaceAsync<Customer>(
                c => c.Id == customer.Id,
                customer,
                new FindOneAndReplaceOptions<Customer> { ReturnDocument = ReturnDocument.After },
                ct);
        }
    }
}
