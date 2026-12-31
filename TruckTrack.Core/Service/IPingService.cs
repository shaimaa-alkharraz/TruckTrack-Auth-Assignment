using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Service
{
  public interface IPingService
{
    Task<PingResponseDto> RecordAsync(int driverId, int tripId, PingRequest request);
}
}