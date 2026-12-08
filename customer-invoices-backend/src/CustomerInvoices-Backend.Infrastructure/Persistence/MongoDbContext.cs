using CustomerInvoices_Backend.Domain.Entities;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CustomerInvoices_Backend.Infrastructure.Persistence
{
    public sealed class MongoDbContext
    {
        public const string CustomersCollection = "customers";
        public const string InvoicesCollection = "invoices";

        public MongoDbContext(IMongoClient client, IOptions<MongoDbSettings> settings)
        {
            Database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoDatabase Database { get; }

        public IMongoCollection<Customer> Customers => Database.GetCollection<Customer>(CustomersCollection);

        public IMongoCollection<Invoice> Invoices => Database.GetCollection<Invoice>(InvoicesCollection);
    }
}
