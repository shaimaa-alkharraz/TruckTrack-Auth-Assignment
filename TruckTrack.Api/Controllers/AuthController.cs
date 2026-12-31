using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Service;

namespace TruckTrack.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            await auth.RegisterAsync(dto);
            return StatusCode(StatusCodes.Status201Created,
                new { message = "Account registered successfully." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
            => Ok(await auth.LoginAsync(dto));

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            await auth.ForgotPasswordAsync(dto);
            return Ok(new
            {
                message = "If the email is registered, a password reset link will be sent."
            });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await auth.ResetPasswordAsync(dto);
            return Ok(new { message = "Password reset successfully." });
        }

        [HttpPost("create-account")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountDto dto)
        {
            await auth.CreateAccountAsync(dto);
            return StatusCode(StatusCodes.Status201Created,
                new { message = "Account created successfully." });
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var idClaim = User.FindFirstValue("sub");
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

            await auth.ChangePasswordAsync(userId, dto);
            return Ok(new { message = "Password changed successfully." });
        }
    }
}