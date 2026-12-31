using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repository
{
    public class LocationPingRepository(AppDbContext context) : ILocationPingRepository
    {
        public void Add(LocationPing ping) => context.LocationPings.Add(ping);
        public Task SaveChangesAsync() => context.SaveChangesAsync();
    }
}