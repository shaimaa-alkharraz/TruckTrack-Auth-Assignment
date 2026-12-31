
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // FR-25: Dashboard Summary
        [HttpGet("summary")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<DashboardSummaryDto>>
            GetSummary()
        {
            var result =
                await _dashboardService.GetSummaryAsync();

            return Ok(result);
        }

        // FR-26: Trips Per Day
        [HttpGet("trips-per-day")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<IActionResult> GetTripsPerDay()
        {
            var result =
                await _dashboardService.GetTripsPerDayAsync();

            return Ok(result);
        }

        // FR-26: Alerts By Type
        [HttpGet("alerts-by-type")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<IActionResult> GetAlertsByType()
        {
            var result =
                await _dashboardService.GetAlertsByTypeAsync();

            return Ok(result);
        }

        // FR-27: Driver Dashboard
        [HttpGet("driver")]
        [Authorize(Roles = "Driver")]
        public async Task<IActionResult> GetDriverDashboard()
        {
            var userIdText =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");

            if (!int.TryParse(userIdText, out var driverId))
                return Unauthorized();

            var result =
                await _dashboardService.GetDriverDashboardAsync(
                    driverId);

            return Ok(result);
        }
    }
}
