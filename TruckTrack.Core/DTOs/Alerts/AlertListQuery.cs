using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Alerts
{
    public class AlertListQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? TripId { get; set; }
        public AlertType? Type { get; set; }
        public AlertStatus? Status { get; set; }
        public string SortBy = "createdAt";
        public string  SortDir = "desc"; 
    }
}
