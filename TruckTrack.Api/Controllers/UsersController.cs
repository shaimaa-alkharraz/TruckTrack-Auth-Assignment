using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResult<UserListItemDto>>> GetList(
            [FromQuery] UserListQuery query,
            CancellationToken cancellationToken)
        {
            var result = await _userService.GetListAsync(query, cancellationToken);
            return Ok(result);
        }
        [HttpGet("drivers")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<List<ActiveDriverDto>>> GetActiveDrivers(
    CancellationToken cancellationToken)
        {
            var drivers = await _userService.GetActiveDriversAsync(cancellationToken);
            return Ok(drivers);
        }
        [HttpPut("{id:int}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(
            int id, [FromBody] UpdateUserRoleDto request, CancellationToken cancellationToken)
        {
            if (!int.TryParse(User.FindFirstValue("sub"), out var adminId) || adminId <= 0)
                return Unauthorized();

            await _userService.UpdateRoleAsync(id, request.RoleId, adminId, cancellationToken);
            return NoContent();
        }

        [HttpPut("{id:int}/active")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetActive(
            int id, [FromBody] UpdateUserActiveDto request, CancellationToken cancellationToken)
        {
            if (!int.TryParse(User.FindFirstValue("sub"), out var adminId) || adminId <= 0)
                return Unauthorized();

            await _userService.SetActiveAsync(id, request.IsActive, adminId, cancellationToken);
            return NoContent();
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<UserDetailsDto>> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return Ok(user);
        }
    }
}