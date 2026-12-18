using CustomerInvoices_Backend.Application.Customers.Exceptions;
using CustomerInvoices_Backend.Application.Customers.Services;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using NSubstitute;

namespace CustomerInvoices_Backend.Api.Tests.Customers
{
    public class CustomersServiceTests
    {
        private readonly ICustomersRepository _customersRepository = Substitute.For<ICustomersRepository>();
        private readonly CustomersService _service;

        public CustomersServiceTests()
        {
            _service = new CustomersService(_customersRepository);
        }

        [Fact]
        public async Task GetByIdAsync_ClienteExiste_DevuelveElCliente()
        {
            var customer = Customer.Crear("Ana Torres", "ana@example.com");
            _customersRepository.GetByIdAsync(customer.Id, Arg.Any<CancellationToken>()).Returns(customer);

            var result = await _service.GetByIdAsync(customer.Id);

            Assert.Same(customer, result);
        }

        [Fact]
        public async Task GetByIdAsync_ClienteNoExiste_DevuelveNull()
        {
            _customersRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Customer?)null);

            var result = await _service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_HayClientes_DevuelveTodos()
        {
            List<Customer> customers =
            [
                Customer.Crear("Ana Torres", "ana@example.com"),
                Customer.Crear("Carlos Ramírez", "carlos@example.com")
            ];
            _customersRepository.GetAll(Arg.Any<CancellationToken>()).Returns(customers);

            var result = await _service.GetAllAsync();

            Assert.Equal(customers, result);
        }

        [Fact]
        public async Task GetAllAsync_SinClientes_DevuelveListaVacia()
        {
            _customersRepository.GetAll(Arg.Any<CancellationToken>()).Returns(new List<Customer>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task CreateAsync_DatosValidos_DevuelveElClienteCreado()
        {
            var before = DateTime.UtcNow;

            var result = await _service.CreateAsync("Ana Torres", "ana@example.com");

            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("Ana Torres", result.Name);
            Assert.Equal("ana@example.com", result.Email);
            Assert.InRange(result.CreatedAt, before, DateTime.UtcNow);
            Assert.Equal(result.CreatedAt, result.UpdatedAt);
        }

        [Fact]
        public async Task CreateAsync_DatosValidos_GuardaElClienteUnaSolaVez()
        {
            var result = await _service.CreateAsync("Ana Torres", "ana@example.com");

            await _customersRepository.Received(1).AddAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
            await _customersRepository.Received(1).AddAsync(result, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_EmailYaExiste_LanzaExcepcionYNoGuarda()
        {
            _customersRepository.EmailExistsAsync("ana@example.com", null, Arg.Any<CancellationToken>()).Returns(true);

            await Assert.ThrowsAsync<CustomerEmailAlreadyExistsException>(() => _service.CreateAsync("Ana Torres", "ana@example.com"));

            await _customersRepository.DidNotReceive().AddAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_ClienteExiste_ActualizaYGuardaLosDatos()
        {
            var customer = Customer.Crear("Ana Torres", "ana@example.com");
            _customersRepository.GetByIdAsync(customer.Id, Arg.Any<CancellationToken>()).Returns(customer);
            _customersRepository.UpdateAsync(customer, Arg.Any<CancellationToken>()).Returns(customer);

            var result = await _service.UpdateAsync(customer.Id, "Ana María Torres", "ana.maria@example.com");

            Assert.Same(customer, result);
            Assert.Equal("Ana María Torres", customer.Name);
            Assert.Equal("ana.maria@example.com", customer.Email);
            Assert.True(customer.UpdatedAt >= customer.CreatedAt);
            await _customersRepository.Received(1).EmailExistsAsync("ana.maria@example.com", customer.Id, Arg.Any<CancellationToken>());
            await _customersRepository.Received(1).UpdateAsync(customer, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_ClienteNoExiste_DevuelveNullYNoGuarda()
        {
            _customersRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Customer?)null);

            var result = await _service.UpdateAsync(Guid.NewGuid(), "Ana Torres", "ana@example.com");

            Assert.Null(result);
            await _customersRepository.DidNotReceive().UpdateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_EmailDeOtroCliente_LanzaExcepcionYNoGuarda()
        {
            var customer = Customer.Crear("Ana Torres", "ana@example.com");
            _customersRepository.GetByIdAsync(customer.Id, Arg.Any<CancellationToken>()).Returns(customer);
            _customersRepository.EmailExistsAsync("carlos@example.com", customer.Id, Arg.Any<CancellationToken>()).Returns(true);

            await Assert.ThrowsAsync<CustomerEmailAlreadyExistsException>(() => _service.UpdateAsync(customer.Id, "Ana Torres", "carlos@example.com"));

            Assert.Equal("ana@example.com", customer.Email);
            await _customersRepository.DidNotReceive().UpdateAsync(Arg.Any<Customer>(), Arg.Any<CancellationToken>());
        }
    }
}
