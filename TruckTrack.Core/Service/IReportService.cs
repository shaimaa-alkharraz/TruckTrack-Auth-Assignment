using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static TruckTrack.Core.DTOs.TripReportDto;

namespace TruckTrack.Core.Service
{
    public interface IReportService 
    { 
        Task<ReportFile> ExportTripsAsync(TripReportQuery query); 
        }
}