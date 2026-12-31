using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repository
{
    public interface ICustomerRepository
    {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<Customer> AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default);

        Task<Customer?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<bool> DeactivateIfNoTripsAsync(
            int customerId,
            CancellationToken cancellationToken = default);

        Task<PagedResult<Customer>> GetListAsync(
            CustomerListQuery query,
            CancellationToken cancellationToken = default);
    }
}
