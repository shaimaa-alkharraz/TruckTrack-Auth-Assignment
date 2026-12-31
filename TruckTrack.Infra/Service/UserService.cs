using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IValidator<UserListQuery> _listValidator;
        private readonly ITripRepository _tripRepository;

        public UserService(
            IUserRepository repository,
            IValidator<UserListQuery> listValidator,
            ITripRepository tripRepository)
        {
            _repository = repository;
            _listValidator = listValidator;
            _tripRepository = tripRepository;
        }
        public async Task<List<ActiveDriverDto>> GetActiveDriversAsync(
    CancellationToken cancellationToken = default)
        {
            
            var drivers = await _repository.GetActiveDriversAsync(cancellationToken);

            return drivers.Select(driver => new ActiveDriverDto(
                Id: driver.Id,
                FullName: driver.FullName,
                PhoneNumber: driver.PhoneNumber,
                LicenceExpiry: driver.LicenceExpiry
            )).ToList();
        }
        public async Task<UserDetailsDto> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdWithRoleAsync(id);

            if (user is null)
            {
                throw new NotFoundException("User not found.");
            }

            return user.ToDetailsDto();
        }

        public async Task UpdateRoleAsync(
            int id, int roleId, int adminId, CancellationToken cancellationToken = default)
        {
            if (id == adminId)
                throw new BadRequestException("You cannot change your own role.");

            var user = await _repository.GetByIdWithRoleAsync(id, cancellationToken)
                ?? throw new NotFoundException("User not found.");

            if (user.RoleId == roleId)
                return;

            if (!await _repository.RoleExistsAsync(roleId, cancellationToken))
                throw new NotFoundException("Role not found.");

            await EnsureDriverIsFreeAsync(user, cancellationToken);
            user.RoleId = roleId;
            await _repository.SaveChangesAsync(cancellationToken);
        }

        public async Task SetActiveAsync(
            int id, bool isActive, int adminId, CancellationToken cancellationToken = default)
        {
            if (id == adminId && !isActive)
                throw new BadRequestException("You cannot deactivate your own account.");

            var user = await _repository.GetByIdWithRoleAsync(id, cancellationToken)
                ?? throw new NotFoundException("User not found.");

            if (user.IsActive == isActive)
                return;

            if (!isActive)
                await EnsureDriverIsFreeAsync(user, cancellationToken);

            user.IsActive = isActive;
            await _repository.SaveChangesAsync(cancellationToken);
        }

        private async Task EnsureDriverIsFreeAsync(User user, CancellationToken cancellationToken)
        {
            if (user.Role.Name == "Driver" &&
                await _tripRepository.IsDriverBusyAsync(user.Id, cancellationToken: cancellationToken))
            {
                throw new ConflictException("The driver is assigned to a Dispatched or InTransit trip.");
            }
        }

        public async Task<PagedResult<UserListItemDto>> GetListAsync(
            UserListQuery query,
            CancellationToken cancellationToken = default)
        {
            await _listValidator.ValidateAndThrowAsync(query, cancellationToken);

            var (users, totalCount) =
                await _repository.GetListAsync(query, cancellationToken);

            var items = users.Select(user => user.ToListItemDto()).ToList();

            return new PagedResult<UserListItemDto>(
                items, query.Page, query.PageSize, totalCount);
        }
    }
}