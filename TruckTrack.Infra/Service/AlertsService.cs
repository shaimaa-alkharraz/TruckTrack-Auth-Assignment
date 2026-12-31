using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{ 
    public class AlertsService(IAlertsRepository alertRepository) : IAlertsService
    {
        public async Task<PagedResult<AlertResponseDto>> GetAllAsync(AlertListQuery query)
        {
            if (query.Page < 1) query.Page = 1;
            if (query.PageSize < 1) query.PageSize = 10;
            if (query.PageSize > 100) query.PageSize = 100;

            var (items, totalCount) = await alertRepository.GetAllAsync(query);

            return new PagedResult<AlertResponseDto>(
                items.Select(a => a.ToDto()).ToList(),
                query.Page,
                query.PageSize,
                totalCount);
        }
        public async Task<AlertResponseDto> GetByIdAsync(int id)
        {
            var alert= await alertRepository.GetByIdAsync(id) ??
                throw new NotFoundException($"Alert {id} not found.");
            return alert.ToDto();
        }

        public async Task<AlertResponseDto> AcknowledgeAsync(int id, int userId)
        {
            var alert= await alertRepository.GetByIdAsync(id) ??
                throw new NotFoundException($"Alert {id} not found.");

            if (alert.Status != AlertStatus.Open)
                throw new BadRequestException($"Only Open alerts can be acknowledged. Current status: {alert.Status}.");

            alert.Status = AlertStatus.Acknowledged;
            alert.HandledById = userId;

            await alertRepository.SaveChangesAsync();

            return alert.ToDto();
        }

        public async Task<AlertResponseDto> ResolveAsync(int id, ResolveAlertDto dto)
        {
            var alert= await alertRepository.GetByIdAsync(id) ??
                throw new NotFoundException($"Alert {id} not found.");

            if(alert.Status != AlertStatus.Acknowledged)
                    throw new BadRequestException($"Only Acknowledged alerts can be resolved. Current status: {alert.Status}.");

            alert.Status= AlertStatus.Resolved;
            alert.ResolutionNote = dto.Note.Trim();

            return alert.ToDto();
        }

        public async Task<AlertResponseDto?> CreateAsync(int tripId, AlertType type, string message, double lat, double lng)
        {
            var now = DateTime.UtcNow;

            if (await alertRepository.ExistsRecentOpenAsync(tripId, type, now.AddMinutes(-5)))
                return null;

            var alert = new Alert
            {
                TripId = tripId,
                Type = type,
                Message = message,
                Latitude = lat,
                Longitude = lng,
                Status = AlertStatus.Open,
                CreatedAt = now
            };

            await alertRepository.AddAsync(alert);
            await alertRepository.SaveChangesAsync();

            return alert.ToDto();
        }
    }
}
