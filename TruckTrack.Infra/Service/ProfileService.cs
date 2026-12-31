using TruckTrack.Core.DTOs.Profile;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using TruckTrack.Core.Storage;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class ProfileService(IUserRepository userRepository, IImageService imageService) : IProfileService
    {
        public async Task<ProfileResponseDto> GetMeAsync(int userId)
        {
           var profile= await userRepository.GetByIdWithRoleAsync(userId) ??
                throw new NotFoundException($"Alert {userId} not found.");

            return profile.ToProfileDto();
        }

        public async Task<ProfileResponseDto> UpdateMeAsync(int userId, UpdateProfileDto dto)
        {
            var user= await userRepository.GetByIdWithRoleAsync(userId) ??
                throw new NotFoundException($"User {userId} not found.");

            
            var hasLicenceInfo = !string.IsNullOrWhiteSpace(dto.LicenceNumber)
                     || dto.LicenceExpiry.HasValue;

            var isDriver = string.Equals(user.Role?.Name, RoleName.Driver.ToString(), 
                StringComparison.OrdinalIgnoreCase);

            if (!isDriver && hasLicenceInfo)
                throw new BadRequestException("Only drivers can set license information.");

            user.FullName = dto.FullName.Trim();
            user.PhoneNumber= dto.PhoneNumber.Trim();
            user.LicenceNumber = dto.LicenceNumber?.Trim();
            user.LicenceExpiry = dto.LicenceExpiry;

            await userRepository.SaveChangesAsync();
            return user.ToProfileDto();
        }

        public async Task<ProfileResponseDto> UpdatePhotoAsync(int userId, Stream content, string fileName, long length)
        {
           var user= await userRepository.GetByIdWithRoleAsync(userId) ??
                throw new NotFoundException($"User {userId} not found.");

            var oldUrl = user.PhotoUrl;

            var newUrl = await imageService.SaveImageAsync("users", content, fileName, length);

            try
            {
                user.PhotoUrl = newUrl;
                await userRepository.SaveChangesAsync();
            }
            catch
            {
                imageService.DeleteImage(newUrl);
                throw;
            }

            imageService.DeleteImage(oldUrl);
            return user.ToProfileDto();
        }
    }
}
