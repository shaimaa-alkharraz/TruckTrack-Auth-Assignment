using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;                 // [NEW] for logging email failures
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;                     // [NEW] for the Trip type in helpers
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using TruckTrack.Core.Storage;
using static TruckTrack.Core.Exceptions.AppExceptions;
// [FIX] removed duplicate "using Microsoft.Extensions.Configuration"

namespace TruckTrack.Infra.Service
{
    public class TripService(
        ITripRepository tripRepo,
        ICustomerRepository customerRepo,
        IZoneRepository zoneRepo,
        ITruckRepository truckRepo,
        IUserRepository userRepo,
        IImageService images,
        IValidator<CreateTripRequest> createValidator,
        IValidator<AssignTripRequest> assignValidator,
        IValidator<CancelTripRequest> cancelValidator,
        IValidator<TripListQuery> listValidator,
        IValidator<RecordPodRequest> podValidator,
        INotificationService notificationService,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<TripService> logger)
        : ITripService
    {
        private const string DriverRoleName = "Driver";
        private const string DispatcherRoleName = "Dispatcher";
        // [FIX] removed unused _emailService field

        // ------------------------------------------------------------
        // FR-10: create trip
        // ------------------------------------------------------------
        public async Task<TripResponseDto> CreateAsync(CreateTripRequest request)
        {
            await createValidator.ValidateAndThrowAsync(request);

            var customer = await customerRepo.GetByIdAsync(request.CustomerId)
                ?? throw new NotFoundException($"Customer {request.CustomerId} was not found.");

            if (!customer.IsActive)
                throw new BadRequestException("Customer is inactive.");                 // [FIX]

            var reference = request.Reference.Trim();
            if (await tripRepo.ReferenceExistsAsync(reference))
                throw new ConflictException($"Trip reference '{reference}' already exists.");

            var zoneIds = request.Stops!.Select(s => s.ZoneId).ToList();
            var zones = await zoneRepo.GetByIdsAsync(zoneIds);

            var missing = zoneIds.Except(zones.Select(z => z.Id)).ToList();
            if (missing.Count > 0)
                throw new NotFoundException($"Zones not found: {string.Join(", ", missing)}.");

            var zonesById = zones.ToDictionary(z => z.Id);
            foreach (var zoneId in zoneIds)
            {
                var zone = zonesById[zoneId];

                if (zone.Type == ZoneType.Restricted)
                    throw new BadRequestException(                                       // [FIX]
                        $"Zone '{zone.Name}' is a Restricted zone and cannot be a stop.");

                if (zone.Type == ZoneType.Delivery && zone.CustomerId != customer.Id)
                    throw new BadRequestException(                                       // [FIX]
                        $"Delivery zone '{zone.Name}' does not belong to this trip's customer.");
            }

            if (!zones.Any(z => z.Type == ZoneType.Delivery))
                throw new BadRequestException("A trip needs at least one Delivery stop."); // [FIX]

            var trip = request.ToEntity(customer);

            await tripRepo.AddAsync(trip);
            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // FR-11: assign truck and driver (status stays Planned)
        // ------------------------------------------------------------
        public async Task<TripResponseDto> AssignAsync(int id, AssignTripRequest request)
        {
            await assignValidator.ValidateAndThrowAsync(request);

            var trip = await tripRepo.GetByIdAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            if (trip.Status != TripStatus.Planned)
                throw new BadRequestException(                                           // [FIX]
                    $"Only Planned trips can be assigned (current status: {trip.Status}).");

            var truck = await truckRepo.GetByIdAsync(request.TruckId)
                ?? throw new NotFoundException($"Truck {request.TruckId} was not found.");

            if (truck.Status != TruckStatus.Available)
                throw new BadRequestException(                                           // [FIX]
                    $"Truck '{truck.PlateNumber}' is not available (status: {truck.Status}).");

            var driver = await userRepo.GetByIdWithRoleAsync(request.DriverId)
                ?? throw new NotFoundException($"Driver {request.DriverId} was not found.");

            if (driver.Role.Name != DriverRoleName)
                throw new BadRequestException("The selected user is not a driver.");     // [FIX]

            if (!driver.IsActive)
                throw new BadRequestException("The selected driver is not active.");     // [FIX]

            await EnsureTruckAndDriverAreFreeAsync(truck.Id, driver.Id, trip.Id);

            trip.TruckId = truck.Id;
            trip.DriverId = driver.Id;
            // [FIX] status is NOT changed here, and no notification: both belong to Dispatch (brief 5.1)

            tripRepo.Update(trip);
            await tripRepo.SaveChangesAsync();

            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // FR-12: dispatch (Planned -> Dispatched) + notify driver
        // ------------------------------------------------------------
        public async Task<TripResponseDto> DispatchAsync(int id)
        {
            var trip = await tripRepo.GetByIdAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            if (trip.Status != TripStatus.Planned)
                throw new BadRequestException(
                    $"Only Planned trips can be dispatched (current status: {trip.Status}).");

            if (trip.TruckId is null || trip.DriverId is null)
                throw new BadRequestException("Assign a truck and a driver before dispatching.");

            var truck = await truckRepo.GetByIdAsync(trip.TruckId.Value)
                ?? throw new NotFoundException($"Truck {trip.TruckId} was not found.");

            if (truck.Status != TruckStatus.Available)
                throw new ConflictException(
                    $"Truck '{truck.PlateNumber}' is no longer available (status: {truck.Status}).");

            var driver = await userRepo.GetByIdWithRoleAsync(trip.DriverId.Value)
                ?? throw new NotFoundException($"Driver {trip.DriverId} was not found.");

            if (!driver.IsActive)
                throw new ConflictException("The assigned driver is no longer active.");

            await EnsureTruckAndDriverAreFreeAsync(truck.Id, driver.Id, trip.Id);   // 409

            trip.Status = TripStatus.Dispatched;       // truck stays Available until Start
            await tripRepo.SaveChangesAsync();

            // [MOVED from Assign] notify the driver
            await notificationService.CreateAsync(
                driver.Id,
                "New Trip Assigned",
                $"You have been assigned to trip {trip.Reference}.");

            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // Cancel (Planned/Dispatched -> Cancelled) + notify driver
        // ------------------------------------------------------------
        public async Task<TripResponseDto> CancelAsync(int id, CancelTripRequest request)
        {
            await cancelValidator.ValidateAndThrowAsync(request);

            var trip = await tripRepo.GetByIdAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            if (trip.Status is not (TripStatus.Planned or TripStatus.Dispatched))
                throw new BadRequestException(
                    $"Only Planned or Dispatched trips can be cancelled (current status: {trip.Status}).");

            trip.Status = TripStatus.Cancelled;
            trip.CancelReason = request.Reason!.Trim();
            await tripRepo.SaveChangesAsync();

            // [NEW] notify the driver (if one was assigned)
            if (trip.DriverId is int driverId)
                await notificationService.CreateAsync(
                    driverId,
                    "Trip Cancelled",
                    $"Trip {trip.Reference} was cancelled: {trip.CancelReason}");

            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // Complete (Delivered -> Completed), truck becomes Available
        // ------------------------------------------------------------
        public async Task<TripResponseDto> CompleteAsync(int id)
        {
            var trip = await tripRepo.GetByIdAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            if (trip.Status != TripStatus.Delivered)
                throw new BadRequestException(
                    $"Only Delivered trips can be completed (current status: {trip.Status}).");

            trip.Status = TripStatus.Completed;
            trip.CompletedAt = DateTime.UtcNow;

            if (trip.TruckId.HasValue)
            {
                var truck = await truckRepo.GetByIdAsync(trip.TruckId.Value);
                if (truck is not null) truck.Status = TruckStatus.Available;
            }

            await tripRepo.SaveChangesAsync();   // same DbContext: saves trip + truck together

            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // FR-13: list
        // ------------------------------------------------------------
        public async Task<PagedResult<TripListItemDto>> GetListAsync(TripListQuery query)
        {
            await listValidator.ValidateAndThrowAsync(query);

            var (items, total) = await tripRepo.GetListAsync(query);

            return new PagedResult<TripListItemDto>(
                items.Select(t => t.ToListItemDto()).ToList(), query.Page, query.PageSize, total);
        }


        // ------------------------------------------------------------
        // FR-15: driver starts the trip (Dispatched -> InTransit)
        // ------------------------------------------------------------
        public async Task<TripResponseDto> StartAsync(int tripId, int driverId)
        {
            var trip = await tripRepo.GetByIdAsync(tripId)
                ?? throw new NotFoundException($"Trip {tripId} was not found.");

            // the trip must belong to the current driver
            if (trip.DriverId != driverId)
                throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.Status != TripStatus.Dispatched)
                throw new BadRequestException(                                           // [FIX]
                    $"Only Dispatched trips can be started (current status: {trip.Status}).");

            // [NEW] 409 if the truck/driver is on another Dispatched/InTransit trip
            await EnsureTruckAndDriverAreFreeAsync(trip.TruckId!.Value, driverId, trip.Id);

            // [NEW] truck becomes OnTrip
            var truck = await truckRepo.GetByIdAsync(trip.TruckId.Value)
                ?? throw new NotFoundException($"Truck {trip.TruckId} was not found.");
            truck.Status = TruckStatus.OnTrip;

            trip.Status = TripStatus.InTransit;
            trip.StartedAt = DateTime.UtcNow;

            await tripRepo.SaveChangesAsync();

            await NotifyDispatchersAsync("Trip Started",
                $"Trip {trip.Reference} has been started by the driver.");

            await SendStartEmailAsync(trip);

            return await GetByIdAsync(trip.Id);
        }

        // ------------------------------------------------------------
        // FR-20: proof of delivery (last Delivery stop => Delivered)
        // ------------------------------------------------------------
        public async Task<PodResponseDto> RecordPodAsync(
            int driverId, int tripId, int zoneId,
            RecordPodRequest request, Stream photo, string fileName, long length)
        {
            await podValidator.ValidateAndThrowAsync(request);

            var trip = await tripRepo.GetForDriverAsync(tripId, driverId)
                ?? throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.Status != TripStatus.InTransit)
                throw new BadRequestException(
                    $"Proof of delivery is accepted only for InTransit trips (current status: {trip.Status}).");

            var stop = trip.Stops.FirstOrDefault(s => s.ZoneId == zoneId)
                ?? throw new NotFoundException($"Zone {zoneId} is not a stop of this trip.");

            if (stop.Zone.Type != ZoneType.Delivery)
                throw new BadRequestException("Only Delivery stops need a proof of delivery.");

            if (stop.PodPhotoUrl is not null)
                throw new ConflictException("This stop already has a proof of delivery.");

            var photoUrl = await images.SaveImageAsync("pod", photo, fileName, length);

            stop.ReceiverName = request.ReceiverName!.Trim();
            stop.PodPhotoUrl = photoUrl;
            stop.ArrivedAt = DateTime.UtcNow;

            var allDelivered = trip.Stops
                .Where(s => s.Zone.Type == ZoneType.Delivery)
                .All(s => s.PodPhotoUrl is not null);

            if (allDelivered)
            {
                trip.Status = TripStatus.Delivered;
                trip.DeliveredAt = DateTime.UtcNow;
            }

            try
            {
                await tripRepo.SaveChangesAsync();
            }
            catch
            {
                images.DeleteImage(photoUrl);
                throw;
            }

            if (allDelivered)
            {
                await NotifyDispatchersAsync("Trip Delivered",
                    $"Trip {trip.Reference} has been delivered by the driver.");

                await SendDeliveredEmailAsync(trip);
            }

            return new PodResponseDto(trip.Id, zoneId, stop.ReceiverName!, photoUrl, trip.Status);
        }


        // ------------------------------------------------------------
        // GET trip details
        // ------------------------------------------------------------
        public async Task<TripResponseDto> GetByIdAsync(int id)
        {
            var trip = await tripRepo.GetByIdWithDetailsAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            return trip.ToDto();
        }


        // ------------------------------------------------------------
        // FR-23: Public trip tracking
        // ------------------------------------------------------------
        public async Task<PublicTrackingDto> GetPublicTrackingAsync(string token)
        {
            var trip = await tripRepo.GetByTrackingTokenAsync(token)
                ?? throw new NotFoundException("Tracking link was not found.");

            if (trip.Status == TripStatus.Completed &&
                trip.CompletedAt.HasValue &&
                DateTime.UtcNow > trip.CompletedAt.Value.AddHours(24))
            {
                throw new NotFoundException("Tracking link has expired.");
            }

            var lastLocation = trip.LocationPings
                .OrderByDescending(p => p.RecordedAt)
                .FirstOrDefault();

            return new PublicTrackingDto
            {
                Status = trip.Status.ToString(),
                ExpectedArrival = trip.ExpectedArrival,
                Stops = trip.Stops
                    .OrderBy(s => s.Sequence)
                   .Select(s => new PublicStopDto(
                       s.Sequence,
                       s.Zone.Name,
                       s.Zone.Type.ToString(),
                       s.ArrivedAt))
                       .ToList(),
                LastLatitude = lastLocation?.Latitude,
                LastLongitude = lastLocation?.Longitude
            };
        }


        // ------------------------------------------------------------
        // FR: Get trip GPS route
        // ------------------------------------------------------------
        public async Task<List<TripRoutePointDto>> GetRouteAsync(int id)
        {
            // Check if trip exists
            var trip = await tripRepo.GetByIdAsync(id)
                ?? throw new NotFoundException($"Trip {id} was not found.");

            // Get GPS points for this trip
            var points = await tripRepo.GetRoutePointsAsync(id);

            // Map GPS points to DTO
            return points.Select(p => new TripRoutePointDto
            {
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                SpeedKmh = p.SpeedKmh,
                RecordedAt = p.RecordedAt
            }).ToList();
        }


        // ------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------
        private async Task EnsureTruckAndDriverAreFreeAsync(int truckId, int driverId, int currentTripId)
        {
            var truckBusy = await tripRepo.IsTruckBusyAsync(truckId, currentTripId);
            var driverBusy = await tripRepo.IsDriverBusyAsync(driverId, currentTripId);

            if (!truckBusy && !driverBusy)
                return;

            var who = truckBusy && driverBusy ? "The truck and the driver are"
                    : truckBusy ? "The truck is"
                    : "The driver is";

            throw new ConflictException(
                $"{who} already on another Dispatched or InTransit trip.");
        }

        // [NEW] shared by Start and POD
        private async Task NotifyDispatchersAsync(string title, string message)
        {
            var dispatchers = await userRepo.GetUsersByRoleAsync(DispatcherRoleName);

            foreach (var dispatcher in dispatchers)
                await notificationService.CreateAsync(dispatcher.Id, title, message);
        }

        // [FIX] email problems must never break a trip that is already saved
        private async Task SendStartEmailAsync(Trip trip)
        {
            if (string.IsNullOrWhiteSpace(trip.CustomerEmail)) return;

            try
            {
                var baseUrl = configuration["Tracking:BaseUrl"]?.TrimEnd('/');
                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    logger.LogWarning("Tracking:BaseUrl is not configured; start email skipped for trip {TripId}.", trip.Id);
                    return;
                }

                var trackingLink = $"{baseUrl}/api/trips/track/{trip.TrackingToken}";

                await emailService.SendEmailAsync(
                    trip.CustomerEmail,
                    $"Your trip {trip.Reference} has started",
                    $"""
                        <p>Hello {trip.CustomerName},</p>
                        <p>Your trip {trip.Reference} has started.</p>
                        <p>Track your shipment here: <a href="{trackingLink}">{trackingLink}</a></p>
                        <p>Thank you for choosing TruckTrack.</p>
                    """);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send start email for trip {TripId}.", trip.Id);
            }
        }

        private async Task SendDeliveredEmailAsync(Trip trip)
        {
            if (string.IsNullOrWhiteSpace(trip.CustomerEmail)) return;

            try
            {
                await emailService.SendEmailAsync(
                    trip.CustomerEmail,
                    $"Your trip {trip.Reference} has been delivered",
                    $"""
                        <p>Hello {trip.CustomerName},</p>
                        <p>We are pleased to inform you that your trip {trip.Reference} has been delivered.</p>
                        <p>Thank you for choosing TruckTrack.</p>
                    """);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send delivered email for trip {TripId}.", trip.Id);
            }
        }
    }
}