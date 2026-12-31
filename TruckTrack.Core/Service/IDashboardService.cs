
using TruckTrack.Core.DTOs;
using static TruckTrack.Core.DTOs.DashboardSummaryDto;

namespace TruckTrack.Core.Service
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();
        Task<List<TripsPerDayDto>> GetTripsPerDayAsync();

        Task<List<AlertsByTypeDto>> GetAlertsByTypeAsync();

        Task<DriverDashboardDto> GetDriverDashboardAsync(int driverId);
    }
}
