using CustomerInvoices_Backend.Application.Customers.Exceptions;
using CustomerInvoices_Backend.Application.Customers.Interfaces;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;

namespace CustomerInvoices_Backend.Application.Customers.Services
{
    public class CustomersService(ICustomersRepository customersRepository) : ICustomersService
    {
        public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await customersRepository.GetByIdAsync(id, ct);
        }

        public async Task<List<Customer>> GetAllAsync(CancellationToken ct = default)
        {
            return await customersRepository.GetAll(ct);
        }

        public async Task<Customer> CreateAsync(string name, string email, CancellationToken ct = default)
        {
            await EnsureEmailIsAvailable(email, null, ct);

            var customer = Customer.Crear(name, email);

            await customersRepository.AddAsync(customer, ct);

            return customer;
        }

        public async Task<Customer?> UpdateAsync(Guid id, string name, string email, CancellationToken ct = default)
        {
            var customer = await customersRepository.GetByIdAsync(id, ct);

            if (customer is null)
            {
                return null;
            }

            await EnsureEmailIsAvailable(email, id, ct);

            customer.Update(name, email);

            return await customersRepository.UpdateAsync(customer, ct);
        }

        private async Task EnsureEmailIsAvailable(string email, Guid? excludeId, CancellationToken ct)
        {
            if (await customersRepository.EmailExistsAsync(email, excludeId, ct))
            {
                throw new CustomerEmailAlreadyExistsException("Ya existe un cliente con ese correo.");
            }
        }
    }
}
