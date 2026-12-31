using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
    public class TripReportDto
    {
        public record TripReportQuery(DateTime From, DateTime To, string Format = "xlsx");
        public record GeoPoint(double Lat, double Lng);
        public record TripReportRow(
            string Reference, string CustomerName, string? Truck, string? Driver,
            DateTime PlannedStart, DateTime ExpectedArrival, DateTime? StartedAt, DateTime? DeliveredAt,
            TripStatus Status, int AlertCount, List<GeoPoint> Points);
        public record ReportFile(byte[] Content, string ContentType, string FileName);
    }
}