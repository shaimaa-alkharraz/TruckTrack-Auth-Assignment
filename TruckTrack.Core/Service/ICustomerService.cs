using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Service
{
    public interface ICustomerService
    {
        Task<CustomerDto> CustomerAsync(
            CreateCustomerDto dto,
            CancellationToken cancellationToken = default);

        Task<CustomerDto> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<CustomerDto> SetActiveAsync(
            int id,
            UpdateCustomerActiveDto dto,
            CancellationToken cancellationToken = default);

        Task<CustomerDto> UpdateAsync(
            int id,
            CreateCustomerDto dto,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<PagedResult<CustomerDto>> GetListAsync(
            CustomerListQuery query,
            CancellationToken cancellationToken = default);
    }
}