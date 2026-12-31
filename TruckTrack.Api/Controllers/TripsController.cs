using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs;
using TruckTrack.Infra.Service;

namespace TruckTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Dispatcher,Driver")]
public class TripsController(ITripService service) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<ActionResult<TripResponseDto>> Create(
        [FromBody] CreateTripRequest request)
    {
        var trip = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = trip.Id }, trip);
    }

    [HttpPut("{id:int}/assign")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<ActionResult<TripResponseDto>> Assign(
        int id, [FromBody] AssignTripRequest request)
    {
        return Ok(await service.AssignAsync(id, request));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripResponseDto>> GetById(int id)
    {
        var trip = await service.GetByIdAsync(id);

        if (User.IsInRole("Driver"))
        {
            var idClaim = User.FindFirst("sub")?.Value;

            if (!int.TryParse(idClaim, out var driverId))
                return Unauthorized();

            if (trip.DriverId != driverId)
                return NotFound();
        }

        return Ok(trip);
    }

    [HttpGet("{id:int}/route")]
    [ProducesResponseType(typeof(List<TripRoutePointDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<TripRoutePointDto>>> GetRoute(int id)
    {
        if (User.IsInRole("Driver"))
        {
            var idClaim = User.FindFirst("sub")?.Value;

            if (!int.TryParse(idClaim, out var driverId))
                return Unauthorized();

            var trip = await service.GetByIdAsync(id);

            if (trip.DriverId != driverId)
                return NotFound();
        }

        var route = await service.GetRouteAsync(id);
        return Ok(route);
    }

    [HttpGet("track/{token}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PublicTrackingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PublicTrackingDto>> GetPublicTracking(
        string token)
    {
        return Ok(await service.GetPublicTrackingAsync(token));
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<IActionResult> GetList([FromQuery] TripListQuery query)
        => Ok(await service.GetListAsync(query));

    [HttpPut("{id:int}/dispatch")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<IActionResult> Dispatch(int id)
        => Ok(await service.DispatchAsync(id));

    [HttpPut("{id:int}/cancel")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<IActionResult> Cancel(int id, [FromBody] CancelTripRequest request)
        => Ok(await service.CancelAsync(id, request));

    [HttpPut("{id:int}/complete")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public async Task<IActionResult> Complete(int id)
        => Ok(await service.CompleteAsync(id));

    [HttpGet("my")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> GetMyTrips([FromQuery] TripListQuery query)
    {
        var idClaim = User.FindFirst("sub")?.Value;

        if (!int.TryParse(idClaim, out var driverId))
            return Unauthorized();

        query.DriverId = driverId;
        return Ok(await service.GetListAsync(query));
    }
}