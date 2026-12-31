
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/trucks")]
    [Authorize(Roles = "Admin,Dispatcher")]
    public class TrucksController : ControllerBase
    {
        private readonly ITruckService _truckService;
        private readonly IWebHostEnvironment _environment;

        public TrucksController(
            ITruckService truckService,
            IWebHostEnvironment environment)
        {
            _truckService = truckService;
            _environment = environment;
        }

        // GET: api/trucks
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] PagedQuery query,
            [FromQuery] TruckStatus? status)
        {
            var result = await _truckService
                .GetAllAsync(query, status);

            return Ok(result);
        }

        // GET: api/trucks/available
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            var result = await _truckService
                .GetAvailableAsync();

            return Ok(result);
        }

        // GET: api/trucks/5
        [HttpGet("{id:int}")]

        public async Task<IActionResult> GetById(int id)
     => Ok(await _truckService.GetByIdAsync(id));


        // POST: api/trucks
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTruckDto dto)
        {
            var created = await _truckService
                .CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        // PUT: api/trucks/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTruckDto dto)
        {
            var updated = await _truckService
                .UpdateAsync(id, dto);

            return Ok(updated);
        }

        // DELETE: api/trucks/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _truckService.DeleteAsync(id);

            return NoContent();
        }

        // POST: api/trucks/5/photo

        [HttpPost("{id:int}/photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPhoto(int id, IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            var updated = await _truckService.UpdatePhotoAsync(id, stream, file.FileName, file.Length);
            return Ok(new { updated.Id, updated.PhotoUrl });
        }
    }
}
