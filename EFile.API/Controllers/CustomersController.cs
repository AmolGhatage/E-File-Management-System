using EFile.Application.Features.Customer.DTOs;
using EFile.Application.Features.Customer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFile.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Auditor")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Auditor")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetAllCustomersAsync();

            return Ok(customers);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCustomer(
            [FromBody] CreateCustomerDto dto)
        {
            await _customerService.CreateCustomerAsync(dto);

            return Ok("Customer created successfully.");
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Auditor")]
        public async Task<IActionResult> GetCustomerById(Guid id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);

            if (customer == null)
                return NotFound("Customer not found.");

            return Ok(customer);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCustomer(
            Guid id,
            [FromBody] UpdateCustomerDto dto)
        {
            await _customerService.UpdateCustomerAsync(id, dto);

            return Ok("Customer updated successfully.");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            await _customerService.DeleteCustomerAsync(id);

            return Ok("Customer deleted successfully.");
        }
    }
}