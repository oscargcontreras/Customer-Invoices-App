using CustomerInvoices_Backend.Api.Requests;
using CustomerInvoices_Backend.Application.Invoices.Interfaces;
using CustomerInvoices_Backend.Application.Invoices.Exceptions;
using CustomerInvoices_Backend.Domain.Entities;
using CustomerInvoices_Backend.Domain.Repositories.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CustomerInvoices_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController(IInvoicesService invoicesService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Invoice>>> GetAll([FromQuery] InvoiceFilters filters, CancellationToken ct)
        {
            return Ok(await invoicesService.GetAllAsync(filters, ct));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Invoice>> GetById(Guid id, CancellationToken ct)
        {
            var invoice = await invoicesService.GetByIdAsync(id, ct);

            return invoice is null ? NotFound() : Ok(invoice);
        }

        [HttpPost]
        public async Task<ActionResult<Invoice>> Create(CreateInvoiceRequest request, CancellationToken ct)
        {
            try
            {
                var invoice = await invoicesService.CreateAsync(request.CustomerId, request.TotalAmount, request.Status, ct);

                return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
            }
            catch (InvalidInvoiceStatusException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
            catch (CustomerNotFoundException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
        }

        [HttpPost("customers/{customerId:guid}/process")]
        public async Task<ActionResult> ProcessByCustomer(Guid customerId, CancellationToken ct)
        {
            try
            {
                var started = await invoicesService.StartProcessingByCustomer(customerId, ct);

                return started ? Accepted() : NotFound();
            }
            catch (Exception ex) when (ex is CustomerWithoutEmailException or InvoiceProcessingInProgressException)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
        }
    }
}
