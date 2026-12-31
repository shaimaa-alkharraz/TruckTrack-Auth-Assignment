
namespace TruckTrack.Core.DTOs
{
    public class DashboardSummaryDto
    {
        public int TrucksOnRoad { get; set; }

        public int TripsToday { get; set; }

        public decimal OnTimeRate { get; set; }

        public int OpenAlerts { get; set; }
        public record TripsPerDayDto(DateTime Date, int Count);

        public record AlertsByTypeDto(string Type, int Count);
        
    }
}
