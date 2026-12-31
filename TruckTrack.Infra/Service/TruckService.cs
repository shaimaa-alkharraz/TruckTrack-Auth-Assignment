
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using TruckTrack.Core.Storage;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
    public class TruckService : ITruckService
    {
        private readonly ITruckRepository _repository;
        private readonly IValidator<CreateTruckDto> _createValidator;
        private readonly IValidator<UpdateTruckDto> _updateValidator;
        private readonly IImageService _images;

        public TruckService(
            ITruckRepository repository,
            IValidator<CreateTruckDto> createValidator,
            IValidator<UpdateTruckDto> updateValidator,
            IImageService images)
        {
            _repository = repository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _images = images;
        }

        // GET: All trucks with pagination, search, filter, sorting
        public async Task<PagedResult<TruckResponseDto>> GetAllAsync(
            PagedQuery query,
            TruckStatus? status = null)
        {
            if (query.Page < 1 ||
                query.PageSize < 1 ||
                query.PageSize > 100)
            {
                throw new BadRequestException(
                    "Invalid pagination values.");
            }

            long skip = ((long)query.Page - 1) * query.PageSize;

            if (skip > int.MaxValue)
                throw new BadRequestException(
                    "Page number is too large.");

            if (status.HasValue &&
                !Enum.IsDefined(status.Value))
            {
                throw new BadRequestException(
                    "Invalid truck status.");
            }

            var trucks = _repository.Query();

            // Search by plate or model
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim();

                trucks = trucks.Where(t =>
                    EF.Functions.ILike(t.PlateNumber, $"%{keyword}%") ||
                    EF.Functions.ILike(t.Model, $"%{keyword}%"));
            }

            // Filter by status
            if (status.HasValue)
            {
                trucks = trucks.Where(t =>
                    t.Status == status.Value);
            }

            int totalCount = await trucks.CountAsync();

            bool descending = string.Equals(
                query.SortDir, "desc",
                StringComparison.OrdinalIgnoreCase);

            string sortBy = query.SortBy?.Trim().ToLowerInvariant()
                ?? "id";

            // Sorting
            trucks = sortBy switch
            {
                "plate" or "platenumber" => descending
                    ? trucks.OrderByDescending(t => t.PlateNumber)
                        .ThenBy(t => t.Id)
                    : trucks.OrderBy(t => t.PlateNumber)
                        .ThenBy(t => t.Id),

                "model" => descending
                    ? trucks.OrderByDescending(t => t.Model)
                        .ThenBy(t => t.Id)
                    : trucks.OrderBy(t => t.Model)
                        .ThenBy(t => t.Id),

                "capacitytons" => descending
                    ? trucks.OrderByDescending(t => t.CapacityTons)
                        .ThenBy(t => t.Id)
                    : trucks.OrderBy(t => t.CapacityTons)
                        .ThenBy(t => t.Id),

                "status" => descending
                    ? trucks.OrderByDescending(t => t.Status)
                        .ThenBy(t => t.Id)
                    : trucks.OrderBy(t => t.Status)
                        .ThenBy(t => t.Id),

                _ => descending
                    ? trucks.OrderByDescending(t => t.Id)
                    : trucks.OrderBy(t => t.Id)
            };

            var items = await trucks
                .Skip((int)skip)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<TruckResponseDto>(
                items.Select(t => t.ToDto()).ToList(),
                query.Page,
                query.PageSize,
                totalCount
            );
        }

        // GET: Truck by ID
        public async Task<TruckResponseDto?> GetByIdAsync(int id)
        {
            var truck = await _repository.GetByIdAsync(id);

            return truck?.ToDto();
        }

        // GET: Available trucks
        public async Task<List<TruckResponseDto>> GetAvailableAsync()
        {
            var trucks = await _repository.Query()
                .Where(t => t.Status == TruckStatus.Available)
                .OrderBy(t => t.PlateNumber)
                .ToListAsync();

            return trucks.Select(t => t.ToDto()).ToList();
        }

        // POST: Create truck
        public async Task<TruckResponseDto> CreateAsync(
            CreateTruckDto dto)
        {
            await _createValidator.ValidateAndThrowAsync(dto);

            var plate = dto.PlateNumber.Trim();

            if (await _repository.PlateExistsAsync(plate))
            {
                throw new ConflictException(
                    "Plate number already exists.");
            }

            var truck = dto.ToEntity();

            // New trucks are always Available
            truck.Status = TruckStatus.Available;

            await _repository.AddAsync(truck);
            await _repository.SaveChangesAsync();

            return truck.ToDto();
        }

        // PUT: Update truck
        public async Task<TruckResponseDto> UpdateAsync(
            int id, UpdateTruckDto dto)
        {
            await _updateValidator.ValidateAndThrowAsync(dto);

            var truck = await _repository.GetByIdAsync(id);

            if (truck == null)
                throw new NotFoundException("Truck not found.");

            // A truck on a trip cannot be moved to maintenance
            if (truck.Status == TruckStatus.OnTrip &&
                dto.Status == TruckStatus.Maintenance)
            {
                throw new ConflictException(
                    "Truck is currently on a trip.");
            }

            // The trip lifecycle controls OnTrip state
            if (truck.Status == TruckStatus.OnTrip &&
                dto.Status != TruckStatus.OnTrip)
            {
                throw new ConflictException(
                    "Truck status is controlled by the trip lifecycle.");
            }

            var plate = dto.PlateNumber.Trim();

            if (await _repository.PlateExistsAsync(plate, id))
            {
                throw new ConflictException(
                    "Plate number already exists.");
            }

            truck.UpdateFromDto(dto);

            await _repository.SaveChangesAsync();

            return truck.ToDto();
        }

        // DELETE: Delete truck
        public async Task DeleteAsync(int id)
        {
            var truck = await _repository.GetByIdAsync(id);

            if (truck == null)
                throw new NotFoundException("Truck not found.");

            bool hasTrips = await _repository.HasTripsAsync(id);

            if (hasTrips)
            {
                throw new ConflictException(
                    "Cannot delete a truck with trips. " +
                    "Set it to Maintenance instead.");
            }

            _repository.Delete(truck);

            await _repository.SaveChangesAsync();
        }

        // Update photo URL after file upload
        public async Task<TruckResponseDto> UpdatePhotoAsync(
     int id, Stream content, string fileName, long length)
        {
            var truck = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException("Truck not found.");   

            var oldUrl = truck.PhotoUrl;
            var newUrl = await _images.SaveImageAsync("trucks", content, fileName, length);

            try
            {
                truck.PhotoUrl = newUrl;
                await _repository.SaveChangesAsync();
            }
            catch
            {
                _images.DeleteImage(newUrl);   
                throw;
            }

            _images.DeleteImage(oldUrl);     
            return truck.ToDto();
        }
    }
}
