using CustomerInvoices_Backend.Application.Abstractions.Email;
using CustomerInvoices_Backend.Application.Invoices.Exceptions;
using CustomerInvoices_Backend.Application.Invoices.Interfaces;
using CustomerInvoices_Backend.Domain.Constants;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories;
using CustomerInvoices_Backend.Domain.Repositories.Filters;
using System.Net;

namespace CustomerInvoices_Backend.Application.Invoices.Services
{
    public class InvoicesService(IInvoicesRepository invoicesRepository, ICustomersRepository customersRepository, IEmailService emailService) : IInvoicesService
    {
        public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await invoicesRepository.GetByIdAsync(id, ct);
        }

        public async Task<List<Invoice>> GetAllAsync(InvoiceFilters filters, CancellationToken ct = default)
        {
            return await invoicesRepository.GetAll(filters, ct);
        }

        public async Task<Invoice> CreateAsync(Guid customerId, int totalAmount, string status, CancellationToken ct = default)
        {
            var invoice = Invoice.Create(status, totalAmount, customerId);

            await invoicesRepository.AddAsync(invoice, ct);

            return invoice;
        }

        public async Task<int?> InvoiceProcessingByCustomer(Guid customerId, CancellationToken ct = default)
        {
            var customer = await customersRepository.GetByIdAsync(customerId, ct);

            if (customer is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new CustomerWithoutEmailException("El cliente no tiene un correo registrado.");
            }

            InvoiceFilters filtersInvoices = new()
            {
                CustomerId = customerId,
                Statuses = [StatusInvoicesConstant.FirstReminder, StatusInvoicesConstant.SecondReminder]
            };

            var invoices = await invoicesRepository.GetAll(filtersInvoices, ct);

            for (var i = 0; i < invoices.Count; i++) 
            {
                switch (invoices[i].Status)
                {
                    case StatusInvoicesConstant.FirstReminder:
                        await SendEmailFirstReminder(customer, invoices[i], ct);
                        invoices[i].UpdateStatus(StatusInvoicesConstant.SecondReminder);
                        await invoicesRepository.UpdateAsync(invoices[i], ct);
                        break;
                    case StatusInvoicesConstant.SecondReminder:
                        await SendEmailSecondReminder(customer, invoices[i], ct);
                        invoices[i].UpdateStatus(StatusInvoicesConstant.DisabledReminder);
                        await invoicesRepository.UpdateAsync(invoices[i], ct);
                        break;
                }
            }

            return invoices.Count;
        }

        private async Task SendEmailFirstReminder(Customer customer, Invoice invoice, CancellationToken ct)
        {
            var emailSettings = new EmailMessage(
                To: [customer.Email],
                Subject: "Primer recordatorio de pago",
                HtmlBody: $"<p>Hola {WebUtility.HtmlEncode(customer.Name)},</p><p>Te recordamos que la factura <strong>{invoice.Id}</strong> por un valor de <strong>{invoice.TotalAmount}</strong> está pendiente de pago y pasará a estado segundo recordatorio.</p>");
            await emailService.SendAsync(emailSettings, ct);
        }

        private async Task SendEmailSecondReminder(Customer customer, Invoice invoice, CancellationToken ct)
        {
            var emailSettings = new EmailMessage(
                To: [customer.Email],
                Subject: "Segundo recordatorio de pago",
                HtmlBody: $"<p>Hola {WebUtility.HtmlEncode(customer.Name)},</p><p>Este es el segundo y último recordatorio: la factura <strong>{invoice.Id}</strong> por un valor de <strong>{invoice.TotalAmount}</strong> sigue pendiente de pago y pasará a estado desactivado.</p>");
            await emailService.SendAsync(emailSettings, ct);
        }
    }
}
