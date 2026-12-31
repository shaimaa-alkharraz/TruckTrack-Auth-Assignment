namespace TruckTrack.Core.DTOs
{

    public record PublicStopDto(
    int Sequence,
    string ZoneName,
    string ZoneType,
    DateTime? ArrivedAt
);
    public class PublicTrackingDto
    {
        public string Status { get; set; } = string.Empty;

        public DateTime ExpectedArrival { get; set; }

        public List<PublicStopDto> Stops { get; set; } = [];

        public double? LastLatitude { get; set; }

        public double? LastLongitude { get; set; }
    }
}