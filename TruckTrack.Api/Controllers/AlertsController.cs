using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public class AlertsController(IAlertsService alertService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<AlertResponseDto>>> GetAll([FromQuery] AlertListQuery query)
        {
            return Ok(await alertService.GetAllAsync(query));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<AlertResponseDto>> GetById(int id)
        {
            return Ok(await alertService.GetByIdAsync(id));
        }

        [HttpPut("{id:int}/acknowledge")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<AlertResponseDto>> Acknowledge(int id)
        {
            var idClaim = User.FindFirstValue("sub");
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            return Ok(await alertService.AcknowledgeAsync(id, userId));
        }

        [HttpPut("{id:int}/resolve")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<AlertResponseDto>> Resolve(int id, [FromQuery] ResolveAlertDto dto)
        {
            return Ok(await alertService.ResolveAsync(id, dto));
        }
    }
}
