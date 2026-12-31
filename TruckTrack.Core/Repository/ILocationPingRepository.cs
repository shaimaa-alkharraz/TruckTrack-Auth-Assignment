using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repository
{
    public interface ILocationPingRepository
    {
         void Add(LocationPing ping);
         Task SaveChangesAsync() ;
    }
}