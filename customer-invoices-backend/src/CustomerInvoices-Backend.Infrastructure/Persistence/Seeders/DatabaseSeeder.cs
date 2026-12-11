using CustomerInvoices_Backend.Domain.Constants;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;

namespace CustomerInvoices_Backend.Infrastructure.Persistence.Seeders
{
    public class DatabaseSeeder(ICustomersRepository customersRepository, IInvoicesRepository invoicesRepository)
    {
        private const int InvoicesPerStatus = 3;

        private static readonly (string Name, string Email)[] Customers =
        [
            ("Ana Torres", "ana.torres@example.com"),
            ("Carlos Ramírez", "carlos.ramirez@example.com"),
            ("Laura Gómez", "laura.gomez@example.com")
        ];

        private static readonly string[] Statuses =
        [
            StatusInvoicesConstant.FirstReminder,
            StatusInvoicesConstant.SecondReminder,
            StatusInvoicesConstant.DisabledReminder
        ];

        public async Task<int> SeedAsync(CancellationToken ct = default)
        {
            var existingEmails = (await customersRepository.GetAll(ct))
                .Select(c => c.Email)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var created = 0;

            foreach (var (name, email) in Customers)
            {
                if (existingEmails.Contains(email))
                {
                    continue;
                }

                var customer = Customer.Crear(name, email);
                await customersRepository.AddAsync(customer, ct);

                var number = 0;

                foreach (var status in Statuses)
                {
                    for (var i = 0; i < InvoicesPerStatus; i++)
                    {
                        number++;
                        await invoicesRepository.AddAsync(Invoice.Create(status, number * 50000, customer.Id), ct);
                    }
                }

                created++;
            }

            return created;
        }
    }
}
