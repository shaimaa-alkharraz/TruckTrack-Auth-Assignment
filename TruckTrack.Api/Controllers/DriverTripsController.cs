using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;
using TruckTrack.Infra.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/driver/trips")]
    [Authorize(Roles = "Driver")]
    public class DriverTripsController(ITripService service, IPingService pingService) : ControllerBase
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue("sub")!);

        [HttpPost("{id:int}/start")]
        public async Task<IActionResult> Start(int id)
            => Ok(await service.StartAsync(id, CurrentUserId));

        [HttpPost("{id:int}/stops/{zoneId:int}/pod")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> RecordPod(
            int id, int zoneId,
            [FromForm] string receiverName,
            IFormFile photo)
        {
            await using var stream = photo.OpenReadStream();

            var result = await service.RecordPodAsync(
                CurrentUserId, id, zoneId,
                new RecordPodRequest(receiverName),
                stream, photo.FileName, photo.Length);

            return Ok(result);
        }
        [HttpPost("{id:int}/pings")]
    public async Task<IActionResult> Ping(int id, PingRequest request)
        => Ok(await pingService.RecordAsync(CurrentUserId, id, request));
    }
}
