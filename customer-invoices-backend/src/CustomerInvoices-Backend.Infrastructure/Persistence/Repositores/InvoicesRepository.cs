using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using CustomerInvoices_Backend.Domain.Repositories.Filters;
using MongoDB.Driver;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Repositores
{
    public class InvoicesRepository(MongoDbContext context) : IInvoicesRepository
    {
        private readonly IMongoCollection<Invoice> _invoices = context.Invoices;

        public Task AddAsync(Invoice invoice, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(invoice);

            return _invoices.InsertOneAsync(invoice, cancellationToken: ct);
        }

        public async Task<List<Invoice>> GetAll(InvoiceFilters filters, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(filters);

            return await _invoices
                .Find(BuildFilter(filters))
                .SortByDescending(i => i.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _invoices
                .Find(i => i.Id == id)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Invoice?> UpdateAsync(Invoice invoice, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(invoice);

            return await _invoices.FindOneAndReplaceAsync<Invoice>(
                i => i.Id == invoice.Id,
                invoice,
                new FindOneAndReplaceOptions<Invoice> { ReturnDocument = ReturnDocument.After },
                ct);
        }

        private static FilterDefinition<Invoice> BuildFilter(InvoiceFilters filters)
        {
            var builder = Builders<Invoice>.Filter;
            var conditions = new List<FilterDefinition<Invoice>>();

            if (filters.CustomerId.HasValue && filters.CustomerId.Value != Guid.Empty)
            {
                conditions.Add(builder.Eq(i => i.CustomerId, filters.CustomerId.Value));
            }

            var statuses = filters.Statuses?
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim().ToLowerInvariant())
                .Distinct()
                .ToList();

            if (statuses is { Count: > 0 })
            {
                conditions.Add(builder.In(i => i.Status, statuses));
            }

            return conditions.Count == 0
                ? builder.Empty
                : builder.And(conditions);
        }
    }
}
