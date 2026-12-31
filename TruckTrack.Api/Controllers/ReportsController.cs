using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.Service;
using static TruckTrack.Core.DTOs.TripReportDto;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin,Dispatcher")]
public class ReportsController(IReportService service) : ControllerBase
{
    [HttpGet("trips")]
    public async Task<IActionResult> ExportTrips([FromQuery] TripReportQuery query)
    {
        var file = await service.ExportTripsAsync(query);
        return File(file.Content, file.ContentType, file.FileName);
    }

}