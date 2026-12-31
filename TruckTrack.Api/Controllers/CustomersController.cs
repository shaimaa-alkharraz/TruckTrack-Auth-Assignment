using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CustomerDto>>> GetList(
            [FromQuery] CustomerListQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _customerService.GetListAsync(query, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create(
            [FromBody] CreateCustomerDto dto,
            CancellationToken cancellationToken)
        {
            var customer = await _customerService.CustomerAsync(dto, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.Id },
                customer);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id, CancellationToken ct)
            => Ok(await _customerService.GetByIdAsync(id, ct));

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CustomerDto>> Update(int id, [FromBody] CreateCustomerDto dto, CancellationToken ct)
            => Ok(await _customerService.UpdateAsync(id, dto, ct));

        [HttpPut("{id:int}/active")]
        public async Task<ActionResult<CustomerDto>> SetActive(int id, [FromBody] UpdateCustomerActiveDto dto, CancellationToken ct)
            => Ok(await _customerService.SetActiveAsync(id, dto, ct));

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            await _customerService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}