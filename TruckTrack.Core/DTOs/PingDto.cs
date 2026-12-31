using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TruckTrack.Core.DTOs
{
    
        public record PingRequest(double Latitude, double Longitude, double SpeedKmh);
        public record PingResponseDto(int TripId, DateTime RecordedAt, IReadOnlyList<int> ArrivedZoneIds, IReadOnlyList<string> Alerts);
    
}