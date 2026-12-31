using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs.Profile;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/Users/me")]
    [Authorize]
    public class ProfileController(IProfileService profileService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ProfileResponseDto>> GetMe()
        {
           var idClaim= User.FindFirstValue("sub");
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();
            return Ok(await profileService.GetMeAsync(userId));
        }

        [HttpPut]
        public async Task<ActionResult<ProfileResponseDto>> UpdateMe(UpdateProfileDto profileDto)
        {
            var idClaim = User.FindFirstValue("sub");
            if(!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            return Ok(await profileService.UpdateMeAsync(userId, profileDto));
        }

        [HttpPost("photo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ProfileResponseDto>> UploadPhoto(IFormFile file)
        {
            var idClaim = User.FindFirstValue("sub");
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            if (file is null || file.Length == 0)
                return BadRequest("Photo file is required.");

            await using var stream = file.OpenReadStream();
            return Ok(await profileService.UpdatePhotoAsync(
                userId, stream, file.FileName, file.Length));
        }
    }
}
