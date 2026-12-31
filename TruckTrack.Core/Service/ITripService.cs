using TruckTrack.Core.DTOs;

namespace TruckTrack.Infra.Service
{
    public interface ITripService
    {
        Task<TripResponseDto> CreateAsync(CreateTripRequest request);

        Task<TripResponseDto> AssignAsync(int id, AssignTripRequest request);

        Task<TripResponseDto> GetByIdAsync(int id);

        Task<PublicTrackingDto> GetPublicTrackingAsync(string token);

        Task<TripResponseDto> DispatchAsync(int id);
        Task<TripResponseDto> CancelAsync(int id, CancelTripRequest request);
        Task<TripResponseDto> CompleteAsync(int id);
        Task<PagedResult<TripListItemDto>> GetListAsync(TripListQuery query);
        Task<TripResponseDto> StartAsync(int id, int driverId);
        Task<PodResponseDto> RecordPodAsync(
            int driverId, int tripId, int zoneId,
            RecordPodRequest request, Stream photo, string fileName, long length);

        Task<List<TripRoutePointDto>> GetRouteAsync(int id);
    }
}
