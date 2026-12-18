using CustomerInvoices_Backend.Application.Abstractions.Email;
using CustomerInvoices_Backend.Application.Invoices.Exceptions;
using CustomerInvoices_Backend.Application.Invoices.Services;
using CustomerInvoices_Backend.Application.Tasks;
using CustomerInvoices_Backend.Domain.Constants;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using CustomerInvoices_Backend.Domain.Repositories.Filters;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Quartz;

namespace CustomerInvoices_Backend.Api.Tests.Invoices
{
    public class InvoicesServiceTests
    {
        private readonly IInvoicesRepository _invoicesRepository = Substitute.For<IInvoicesRepository>();
        private readonly ICustomersRepository _customersRepository = Substitute.For<ICustomersRepository>();
        private readonly IEmailService _emailService = Substitute.For<IEmailService>();
        private readonly IScheduler _scheduler = Substitute.For<IScheduler>();
        private readonly InvoicesService _service;

        public InvoicesServiceTests()
        {
            var schedulerFactory = Substitute.For<ISchedulerFactory>();
            schedulerFactory.GetScheduler(Arg.Any<CancellationToken>()).Returns(_scheduler);

            _service = new InvoicesService(_invoicesRepository, _customersRepository, _emailService, schedulerFactory);
        }

        [Fact]
        public async Task GetByIdAsync_FacturaExiste_DevuelveLaFactura()
        {
            var invoice = Invoice.Create(StatusInvoicesConstant.FirstReminder, 50000, Guid.NewGuid());
            _invoicesRepository.GetByIdAsync(invoice.Id, Arg.Any<CancellationToken>()).Returns(invoice);

            var result = await _service.GetByIdAsync(invoice.Id);

            Assert.Same(invoice, result);
        }

        [Fact]
        public async Task GetByIdAsync_FacturaNoExiste_DevuelveNull()
        {
            _invoicesRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Invoice?)null);

            var result = await _service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ConFiltros_LosPasaAlRepositorioYDevuelveSusFacturas()
        {
            var customerId = Guid.NewGuid();
            var filters = new InvoiceFilters { CustomerId = customerId, Statuses = [StatusInvoicesConstant.FirstReminder] };
            List<Invoice> invoices = [Invoice.Create(StatusInvoicesConstant.FirstReminder, 50000, customerId)];
            _invoicesRepository.GetAll(filters, Arg.Any<CancellationToken>()).Returns(invoices);

            var result = await _service.GetAllAsync(filters);

            Assert.Equal(invoices, result);
        }

        [Fact]
        public async Task GetAllAsync_SinCoincidencias_DevuelveListaVacia()
        {
            SetupInvoices();

            var result = await _service.GetAllAsync(new InvoiceFilters());

            Assert.Empty(result);
        }

        [Fact]
        public async Task CreateAsync_DatosValidos_DevuelveLaFacturaCreada()
        {
            var customerId = SetupCustomer().Id;
            var before = DateTime.UtcNow;

            var result = await _service.CreateAsync(customerId, 50000, StatusInvoicesConstant.FirstReminder);

            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal(customerId, result.CustomerId);
            Assert.Equal(50000, result.TotalAmount);
            Assert.Equal(StatusInvoicesConstant.FirstReminder, result.Status);
            Assert.InRange(result.CreatedAt, before, DateTime.UtcNow);
            Assert.Equal(result.CreatedAt, result.UpdatedAt);
        }

        [Fact]
        public async Task CreateAsync_DatosValidos_GuardaLaFacturaUnaSolaVez()
        {
            var result = await _service.CreateAsync(SetupCustomer().Id, 50000, StatusInvoicesConstant.FirstReminder);

            await _invoicesRepository.Received(1).AddAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
            await _invoicesRepository.Received(1).AddAsync(result, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_ClienteNoExiste_LanzaExcepcionYNoGuarda()
        {
            await Assert.ThrowsAsync<CustomerNotFoundException>(() => _service.CreateAsync(Guid.NewGuid(), 50000, StatusInvoicesConstant.FirstReminder));

            await _invoicesRepository.DidNotReceive().AddAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData("")]
        [InlineData("pagada")]
        [InlineData("PrimerRecordatorio")]
        public async Task CreateAsync_EstadoNoPermitido_LanzaExcepcionYNoGuarda(string status)
        {
            var customer = SetupCustomer();

            await Assert.ThrowsAsync<InvalidInvoiceStatusException>(() => _service.CreateAsync(customer.Id, 50000, status));

            await _invoicesRepository.DidNotReceive().AddAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_ClienteNoExiste_DevuelveNullYNoEnviaCorreos()
        {
            var result = await _service.InvoiceProcessingByCustomer(Guid.NewGuid());

            Assert.Null(result);
            await AssertEmailsSent(0);
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_ClienteSinCorreo_LanzaExcepcion()
        {
            var customer = SetupCustomer(email: "");

            await Assert.ThrowsAsync<CustomerWithoutEmailException>(() => _service.InvoiceProcessingByCustomer(customer.Id));

            await AssertEmailsSent(0);
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_PrimerRecordatorio_EnviaCorreoYPasaASegundoRecordatorio()
        {
            var customer = SetupCustomer();
            var invoice = Invoice.Create(StatusInvoicesConstant.FirstReminder, 50000, customer.Id);
            SetupInvoices(invoice);

            await _service.InvoiceProcessingByCustomer(customer.Id);

            Assert.Equal(StatusInvoicesConstant.SecondReminder, invoice.Status);
            await _invoicesRepository.Received(1).UpdateAsync(invoice, Arg.Any<CancellationToken>());
            await AssertEmailsSent(1);
            await AssertReminderSent(customer, invoice, "Primer recordatorio de pago");
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_SegundoRecordatorio_EnviaCorreoYPasaADesactivado()
        {
            var customer = SetupCustomer();
            var invoice = Invoice.Create(StatusInvoicesConstant.SecondReminder, 50000, customer.Id);
            SetupInvoices(invoice);

            await _service.InvoiceProcessingByCustomer(customer.Id);

            Assert.Equal(StatusInvoicesConstant.DisabledReminder, invoice.Status);
            await _invoicesRepository.Received(1).UpdateAsync(invoice, Arg.Any<CancellationToken>());
            await AssertEmailsSent(1);
            await AssertReminderSent(customer, invoice, "Segundo recordatorio de pago");
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_VariasFacturas_CadaUnaAvanzaUnEstadoYDevuelveElTotal()
        {
            var customer = SetupCustomer();
            var first = Invoice.Create(StatusInvoicesConstant.FirstReminder, 50000, customer.Id);
            var second = Invoice.Create(StatusInvoicesConstant.SecondReminder, 100000, customer.Id);
            var third = Invoice.Create(StatusInvoicesConstant.FirstReminder, 150000, customer.Id);
            SetupInvoices(first, second, third);

            var result = await _service.InvoiceProcessingByCustomer(customer.Id);

            Assert.Equal(3, result);
            Assert.Equal(StatusInvoicesConstant.SecondReminder, first.Status);
            Assert.Equal(StatusInvoicesConstant.DisabledReminder, second.Status);
            Assert.Equal(StatusInvoicesConstant.SecondReminder, third.Status);
            await _invoicesRepository.Received(3).UpdateAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
            await AssertEmailsSent(3);
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_ClienteValido_BuscaSoloSusFacturasPendientes()
        {
            var customer = SetupCustomer();
            InvoiceFilters? usedFilters = null;
            _invoicesRepository
                .GetAll(Arg.Do<InvoiceFilters>(f => usedFilters = f), Arg.Any<CancellationToken>())
                .Returns(new List<Invoice>());

            await _service.InvoiceProcessingByCustomer(customer.Id);

            Assert.NotNull(usedFilters);
            Assert.Equal(customer.Id, usedFilters.CustomerId);
            Assert.Equal([StatusInvoicesConstant.FirstReminder, StatusInvoicesConstant.SecondReminder], usedFilters.Statuses);
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_SinFacturasPendientes_DevuelveCeroYNoEnviaCorreos()
        {
            var customer = SetupCustomer();
            SetupInvoices();

            var result = await _service.InvoiceProcessingByCustomer(customer.Id);

            Assert.Equal(0, result);
            await AssertEmailsSent(0);
        }

        [Fact]
        public async Task InvoiceProcessingByCustomer_FallaElCorreo_LaFacturaNoCambiaDeEstado()
        {
            var customer = SetupCustomer();
            var invoice = Invoice.Create(StatusInvoicesConstant.FirstReminder, 50000, customer.Id);
            SetupInvoices(invoice);
            _emailService
                .SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>())
                .ThrowsAsync(new InvalidOperationException("SMTP no disponible"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.InvoiceProcessingByCustomer(customer.Id));

            Assert.Equal(StatusInvoicesConstant.FirstReminder, invoice.Status);
            await _invoicesRepository.DidNotReceive().UpdateAsync(Arg.Any<Invoice>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task StartProcessingByCustomer_ClienteNoExiste_DevuelveFalseYNoProgramaLaTarea()
        {
            var result = await _service.StartProcessingByCustomer(Guid.NewGuid());

            Assert.False(result);
            Assert.Empty(_scheduler.ReceivedCalls());
        }

        [Fact]
        public async Task StartProcessingByCustomer_ClienteSinCorreo_LanzaExcepcionYNoProgramaLaTarea()
        {
            var customer = SetupCustomer(email: "");

            await Assert.ThrowsAsync<CustomerWithoutEmailException>(() => _service.StartProcessingByCustomer(customer.Id));

            Assert.Empty(_scheduler.ReceivedCalls());
        }

        [Fact]
        public async Task StartProcessingByCustomer_ClienteValido_ProgramaLaTareaYDevuelveTrue()
        {
            var customer = SetupCustomer();

            var result = await _service.StartProcessingByCustomer(customer.Id);

            Assert.True(result);
            await _scheduler.Received(1).ScheduleJob(
                Arg.Is<IJobDetail>(job =>
                    job.Key.Name == $"process-invoices-{customer.Id}" &&
                    job.JobDataMap.GetString(InvoiceProcessingByCustomerTask.CustomerIdKey) == customer.Id.ToString()),
                Arg.Any<ITrigger>(),
                cancellationToken: Arg.Any<CancellationToken>());
            await AssertEmailsSent(0);
        }

        [Fact]
        public async Task StartProcessingByCustomer_ProcesoEnCurso_LanzaExcepcion()
        {
            var customer = SetupCustomer();
            _scheduler
                .ScheduleJob(Arg.Any<IJobDetail>(), Arg.Any<ITrigger>(), cancellationToken: Arg.Any<CancellationToken>())
                .ThrowsAsyncForAnyArgs(new ObjectAlreadyExistsException("La tarea ya existe"));

            await Assert.ThrowsAsync<InvoiceProcessingInProgressException>(() => _service.StartProcessingByCustomer(customer.Id));
        }

        private Customer SetupCustomer(string email = "ana@example.com")
        {
            var customer = Customer.Crear("Ana Torres", email);
            _customersRepository.GetByIdAsync(customer.Id, Arg.Any<CancellationToken>()).Returns(customer);

            return customer;
        }

        private void SetupInvoices(params Invoice[] invoices)
        {
            _invoicesRepository.GetAll(Arg.Any<InvoiceFilters>(), Arg.Any<CancellationToken>()).Returns(invoices.ToList());
        }

        private Task AssertEmailsSent(int count)
        {
            return _emailService.Received(count).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
        }

        private Task AssertReminderSent(Customer customer, Invoice invoice, string subject)
        {
            return _emailService.Received(1).SendAsync(
                Arg.Is<EmailMessage>(m =>
                    m.To.Single() == customer.Email &&
                    m.Subject == subject &&
                    m.HtmlBody.Contains(invoice.Id.ToString())),
                Arg.Any<CancellationToken>());
        }
    }
}
