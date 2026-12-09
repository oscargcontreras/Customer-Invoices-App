using CustomerInvoices_Backend.Application.Customers.Interfaces;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;

namespace CustomerInvoices_Backend.Application.Customers.Services
{
    public class CustomersService(ICustomersRepository customersRepository) : ICustomersService
    {
        public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return customersRepository.GetByIdAsync(id, ct);
        }

        public Task<List<Customer>> GetAllAsync(CancellationToken ct = default)
        {
            return customersRepository.GetAll(ct);
        }

        public async Task<Customer> CreateAsync(string name, CancellationToken ct = default)
        {
            var customer = Customer.Crear(name);

            await customersRepository.AddAsync(customer, ct);

            return customer;
        }
    }
}
