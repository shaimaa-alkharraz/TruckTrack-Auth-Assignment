using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Service
{
    public interface IAlertService
    {
        Task CreateAsync(Alert alert);
    }
}