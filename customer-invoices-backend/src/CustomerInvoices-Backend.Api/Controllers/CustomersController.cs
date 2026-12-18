using CustomerInvoices_Backend.Api.Requests;
using CustomerInvoices_Backend.Application.Customers.Exceptions;
using CustomerInvoices_Backend.Application.Customers.Interfaces;
using CustomerInvoices_Backend.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CustomerInvoices_Backend.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController(ICustomersService customersService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetAll(CancellationToken ct)
        {
            return Ok(await customersService.GetAllAsync(ct));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Customer>> GetById(Guid id, CancellationToken ct)
        {
            var customer = await customersService.GetByIdAsync(id, ct);

            return customer is null ? NotFound() : Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> Create(CreateCustomerRequest request, CancellationToken ct)
        {
            try
            {
                var customer = await customersService.CreateAsync(request.Name, request.Email, ct);

                return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
            }
            catch (CustomerEmailAlreadyExistsException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Customer>> Update(Guid id, UpdateCustomerRequest request, CancellationToken ct)
        {
            try
            {
                var customer = await customersService.UpdateAsync(id, request.Name, request.Email, ct);

                return customer is null ? NotFound() : Ok(customer);
            }
            catch (CustomerEmailAlreadyExistsException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
        }
    }
}
