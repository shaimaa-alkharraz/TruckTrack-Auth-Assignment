
using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class ZoneService : IZoneService
    {
        private readonly IZoneRepository _zoneRepository;

        public ZoneService(IZoneRepository zoneRepository)
        {
            _zoneRepository = zoneRepository;
        }

        public async Task<ZoneDto> GetByIdAsync(int id)
        {
            var zone = await _zoneRepository.GetByIdAsync(id);

            if (zone == null)
                throw new NotFoundException("Zone not found.");

            return zone.ToDto();
        }


        public async Task<PagedResult<ZoneDto>> GetAllAsync(int page, int pageSize)
        {
            var pagedZones = await _zoneRepository.GetAllAsync(page, pageSize);

            var zoneDtos = pagedZones.Items
                .Select(z => z.ToDto())
                .ToList();

            return new PagedResult<ZoneDto>(
                zoneDtos,
                pagedZones.Page,
                pagedZones.PageSize,
                pagedZones.TotalCount
            );
        }


        public async Task<ZoneDto> CreateAsync(CreateZoneDto dto)
        {
            await ValidateZoneAsync(dto);

            var zone = dto.ToEntity();

            await _zoneRepository.AddAsync(zone);
            await _zoneRepository.SaveChangesAsync();

            return zone.ToDto();
        }

        public async Task UpdateAsync(int id, CreateZoneDto dto)
        {
            var zone = await _zoneRepository.GetByIdAsync(id);

            if (zone == null)
                throw new NotFoundException("Zone not found.");

            await ValidateZoneAsync(dto);

            zone.CustomerId = dto.CustomerId;
            zone.Name = dto.Name;
            zone.Type = dto.Type;
            zone.Latitude = dto.Latitude;
            zone.Longitude = dto.Longitude;
            zone.RadiusMeters = dto.RadiusMeters;

            _zoneRepository.Update(zone);

            await _zoneRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var zone = await _zoneRepository.GetByIdAsync(id);

            if (zone == null)
                throw new NotFoundException("Zone not found.");

            // Checks whether the zone is associated with any trip stops.
            bool hasTripStops = await _zoneRepository.HasTripStopsAsync(id);

            if (hasTripStops)
                throw new ConflictException(
                    "Cannot delete a zone that is associated with trip stops.");

            _zoneRepository.Delete(zone);

            await _zoneRepository.SaveChangesAsync();

            return true;
        }

        private async Task ValidateZoneAsync(CreateZoneDto dto)
        {
            if (!Enum.IsDefined(typeof(ZoneType), dto.Type))
                throw new ValidationException("Invalid zone type.");

            if (dto.Type == ZoneType.Delivery && dto.CustomerId == null)
                throw new ValidationException("Delivery zone must have a customer.");

            if (dto.Type != ZoneType.Delivery && dto.CustomerId != null)
                throw new ValidationException("Only Delivery zones can have a customer.");

            if (dto.CustomerId.HasValue)
            {
                bool customerExists = await _zoneRepository
                    .CustomerExistsAsync(dto.CustomerId.Value);

                if (!customerExists)
                    throw new ValidationException("Customer does not exist.");
            }
        }
    }
}
