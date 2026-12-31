
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Service
{
    public interface IZoneService
    {
        Task<ZoneDto?> GetByIdAsync(int id);

        Task<PagedResult<ZoneDto>> GetAllAsync(int page, int pageSize);

        Task<ZoneDto> CreateAsync(CreateZoneDto dto);

        Task UpdateAsync(int id, CreateZoneDto dto);

        Task<bool> DeleteAsync(int id);

    }
}
