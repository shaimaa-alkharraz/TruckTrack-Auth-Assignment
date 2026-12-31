
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Service
{
    public interface ITruckService
    {
        Task<PagedResult<TruckResponseDto>> GetAllAsync(
            PagedQuery query,
            TruckStatus? status = null);

        Task<TruckResponseDto?> GetByIdAsync(int id);

        Task<List<TruckResponseDto>> GetAvailableAsync();

        Task<TruckResponseDto> CreateAsync(CreateTruckDto dto);

        Task<TruckResponseDto> UpdateAsync(
            int id, UpdateTruckDto dto);

        Task DeleteAsync(int id);

        Task<TruckResponseDto> UpdatePhotoAsync(
     int id, Stream content, string fileName, long length);
    }
}
