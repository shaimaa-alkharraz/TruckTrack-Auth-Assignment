using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Security;
using TruckTrack.Core.Service;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class AuthService(
        AppDbContext context,
        IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokens,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<AuthService> logger) : IAuthService
    {
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrEmpty(dto.Password))
                throw new UnauthorizedException("Invalid email or password.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await users.GetByEmailAsync(email);

            if (user is null || !user.IsActive || !hasher.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password.");

            var roleName = user.Role?.Name ?? string.Empty;
            var (accessToken, expiresAt) = tokens.CreateToken(user);

            return new AuthResponseDto(
                accessToken,
                "Bearer",
                expiresAt,
                user.Id,
                user.FullName,
                user.Email,
                roleName,
                user.MustChangePassword);
        }

        public async Task CreateAccountAsync(CreateAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
                string.IsNullOrWhiteSpace(dto.Password))
                throw new ValidationException("All required fields must be provided.");

            if (dto.Password.Length < 12)
                throw new ValidationException("Password must contain at least 12 characters.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var existingUser = await users.GetByEmailAsync(email);
            if (existingUser is not null)
                throw new ConflictException("Email is already registered.");

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Id == dto.RoleId)
                ?? throw new NotFoundException($"Role {dto.RoleId} was not found.");

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                PasswordHash = hasher.Hash(dto.Password),
                RoleId = role.Id,
                IsActive = true,
                MustChangePassword = true
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.PhoneNumber) ||
                string.IsNullOrWhiteSpace(dto.Password))
                throw new ValidationException("All required fields must be provided.");

            var email = dto.Email.Trim().ToLowerInvariant();

            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
                throw new ValidationException("Invalid email address.");

            if (dto.Password.Length < 12)
                throw new ValidationException("Password must contain at least 12 characters.");

            if (dto.Password != dto.ConfirmPassword)
                throw new ValidationException("Passwords do not match.");

            if (await context.Users.AnyAsync(u => u.Email == email))
                throw new ConflictException("Email is already registered.");

            var role = await context.Roles.FirstOrDefaultAsync(
                r => r.Name == "RegisteredUser")
                ?? throw new InvalidOperationException("Registration role is missing.");

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                PasswordHash = hasher.Hash(dto.Password),
                RoleId = role.Id,
                IsActive = true,
                MustChangePassword = false
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive)
                ?? throw new UnauthorizedException("User not found.");

            if (!hasher.Verify(dto.CurrentPassword ?? string.Empty, user.PasswordHash))
                throw new BadRequestException("Current password is incorrect.");

            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 12)
                throw new BadRequestException("Password must contain at least 12 characters.");

            if (dto.NewPassword != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (dto.NewPassword == dto.CurrentPassword)
                throw new BadRequestException("New password must be different.");

            user.PasswordHash = hasher.Hash(dto.NewPassword);
            user.MustChangePassword = false;
            user.PasswordResetTokenHash = null;
            user.PasswordResetExpiresAtUtc = null;

            await context.SaveChangesAsync();
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await context.Users.FirstOrDefaultAsync(
                u => u.Email == email && u.IsActive);

            if (user is null)
                return;

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            user.PasswordResetTokenHash = HashResetToken(token);
            user.PasswordResetExpiresAtUtc = DateTime.UtcNow.AddMinutes(15);

            await context.SaveChangesAsync();

            var frontendUrl = (configuration["Frontend:BaseUrl"]
                ?? "http://localhost:4200").TrimEnd('/');

            var link = $"{frontendUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";

            var safeLink = System.Net.WebUtility.HtmlEncode(link);

            var body = $"""
                <h2>TruckTrack Password Reset</h2>
                <p>Click the link below to reset your password.</p>
                <p><a href="{safeLink}">Reset password</a></p>
                <p>This link expires in 15 minutes and can only be used once.</p>
                <p>If you did not request this, ignore this email.</p>
                """;

            try
            {
                await emailService.SendEmailAsync(
                    user.Email,
                    "Reset your TruckTrack password",
                    body);
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    "Password reset email delivery failed: {ErrorType}",
                    ex.GetType().Name);
            }
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NewPassword) ||
                dto.NewPassword.Length < 12)
                throw new BadRequestException("Password must contain at least 12 characters.");

            if (dto.NewPassword != dto.ConfirmPassword)
                throw new BadRequestException("Passwords do not match.");

            if (string.IsNullOrWhiteSpace(dto.Token) || dto.Token.Length != 64)
                throw new BadRequestException("Invalid or expired reset link.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var tokenHash = HashResetToken(dto.Token);

            var query = context.Users.Where(u =>
                u.Email == email &&
                u.IsActive &&
                u.PasswordResetTokenHash == tokenHash &&
                u.PasswordResetExpiresAtUtc > DateTime.UtcNow);

            if (!await query.AnyAsync())
                throw new BadRequestException("Invalid or expired reset link.");

            var newHash = hasher.Hash(dto.NewPassword);

            var updated = await query.ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.PasswordHash, newHash)
                .SetProperty(u => u.MustChangePassword, false)
                .SetProperty(u => u.PasswordResetTokenHash, (string?)null)
                .SetProperty(u => u.PasswordResetExpiresAtUtc, (DateTime?)null));

            if (updated != 1)
                throw new BadRequestException("Invalid or expired reset link.");
        }

        private static string HashResetToken(string token)
        {
            return Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }
    }
}