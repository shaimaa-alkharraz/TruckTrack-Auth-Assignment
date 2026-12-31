using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Service
{
    public interface IAlertsService
    {
        Task<PagedResult<AlertResponseDto>> GetAllAsync(AlertListQuery query);
        Task<AlertResponseDto> GetByIdAsync(int id);
        Task<AlertResponseDto> AcknowledgeAsync(int id, int userId);
        Task<AlertResponseDto> ResolveAsync(int id, ResolveAlertDto dto);
        Task<AlertResponseDto?> CreateAsync(int tripId, AlertType type, string message, double lat, double lng);
    }
}
