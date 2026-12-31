using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Data.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Roles.AnyAsync(cancellationToken))
        {
            if (!await context.Roles.AnyAsync(
                r => r.Name == "RegisteredUser", cancellationToken))
            {
                context.Roles.Add(new Role
                {
                    Name = "RegisteredUser",
                    UserRole = RoleName.RegisteredUser
                });
                await context.SaveChangesAsync(cancellationToken);
            }

            return;
        }

        var now = DateTime.UtcNow;

        // 1. Roles (Admin, Dispatcher, Driver, RegisteredUser)
        var adminRole = new Role { Name = "Admin" };
        var dispatcherRole = new Role { Name = "Dispatcher" };
        var driverRole = new Role { Name = "Driver" };
        var registeredRole = new Role
        {
            Name = "RegisteredUser",
            UserRole = RoleName.RegisteredUser
        };

        await context.Roles.AddRangeAsync(
            [adminRole, dispatcherRole, driverRole, registeredRole],
            cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        // 2. Users: 1 Admin, 2 Dispatchers, 6 Drivers
        var defaultPasswordHash = HashPassword("TruckTrack@2026!");

        var adminUser = new User
        {
            Role = adminRole,
            FullName = "Tariq Mansour",
            Email = "admin@trucktrack.local",
            PasswordHash = defaultPasswordHash,
            PhoneNumber = "+962790000001",
            PhotoUrl = "/uploads/avatars/admin.png",
            IsActive = true,
            MustChangePassword = false
        };

        var dispatcher1 = new User
        {
            Role = dispatcherRole,
            FullName = "Nadia Al-Khatib",
            Email = "dispatcher1@trucktrack.local",
            PasswordHash = defaultPasswordHash,
            PhoneNumber = "+962790000002",
            PhotoUrl = "/uploads/avatars/dispatcher1.png",
            IsActive = true,
            MustChangePassword = false
        };

        var dispatcher2 = new User
        {
            Role = dispatcherRole,
            FullName = "Zaid Haddad",
            Email = "dispatcher2@trucktrack.local",
            PasswordHash = defaultPasswordHash,
            PhoneNumber = "+962790000003",
            PhotoUrl = "/uploads/avatars/dispatcher2.png",
            IsActive = true,
            MustChangePassword = false
        };

        var drivers = new List<User>
        {
            new()
            {
                Role = driverRole,
                FullName = "Omar Qasem",
                Email = "driver1@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000101",
                PhotoUrl = "/uploads/avatars/driver1.png",
                LicenceNumber = "JO-DRV-1001",
                LicenceExpiry = DateOnly.FromDateTime(now.AddYears(2)),
                IsActive = true,
                MustChangePassword = false
            },
            new()
            {
                Role = driverRole,
                FullName = "Khaled Smadi",
                Email = "driver2@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000102",
                PhotoUrl = "/uploads/avatars/driver2.png",
                LicenceNumber = "JO-DRV-1002",
                LicenceExpiry = DateOnly.FromDateTime(now.AddYears(1).AddMonths(6)),
                IsActive = true,
                MustChangePassword = false
            },
            new()
            {
                Role = driverRole,
                FullName = "Yousef Abbadi",
                Email = "driver3@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000103",
                PhotoUrl = "/uploads/avatars/driver3.png",
                LicenceNumber = "JO-DRV-1003",
                LicenceExpiry = DateOnly.FromDateTime(now.AddYears(3)),
                IsActive = true,
                MustChangePassword = false
            },
            new()
            {
                Role = driverRole,
                FullName = "Rami Darwish",
                Email = "driver4@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000104",
                PhotoUrl = "/uploads/avatars/driver4.png",
                LicenceNumber = "JO-DRV-1004",
                LicenceExpiry = DateOnly.FromDateTime(now.AddMonths(14)),
                IsActive = true,
                MustChangePassword = false
            },
            new()
            {
                Role = driverRole,
                FullName = "Mahmoud Jarrah",
                Email = "driver5@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000105",
                PhotoUrl = "/uploads/avatars/driver5.png",
                LicenceNumber = "JO-DRV-1005",
                LicenceExpiry = DateOnly.FromDateTime(now.AddYears(2).AddMonths(3)),
                IsActive = true,
                MustChangePassword = false
            },
            new()
            {
                Role = driverRole,
                FullName = "Samer Nabulsi",
                Email = "driver6@trucktrack.local",
                PasswordHash = defaultPasswordHash,
                PhoneNumber = "+962790000106",
                PhotoUrl = "/uploads/avatars/driver6.png",
                LicenceNumber = "JO-DRV-1006",
                LicenceExpiry = DateOnly.FromDateTime(now.AddYears(1)),
                IsActive = true,
                MustChangePassword = false
            }
        };

        var allUsers = new List<User> { adminUser, dispatcher1, dispatcher2 };
        allUsers.AddRange(drivers);
        await context.Users.AddRangeAsync(allUsers, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        // 3. Customers (4 customers)
        var customers = new List<Customer>
        {
            new()
            {
                Name = "Levant Retail Markets",
                Phone = "+96265501001",
                Email = "orders@levantretail.example.com",
                IsActive = true
            },
            new()
            {
                Name = "Amman Cold Chain Co.",
                Phone = "+96265501002",
                Email = "dispatch@ammancoldchain.example.com",
                IsActive = true
            },
            new()
            {
                Name = "North Industrial Supplies",
                Phone = "+96227201003",
                Email = "logistics@northindustrial.example.com",
                IsActive = true
            },
            new()
            {
                Name = "Al-Urdun Pharma Distribution",
                Phone = "+96265501004",
                Email = "supply@urdunpharma.example.com",
                IsActive = true
            }
        };

        await context.Customers.AddRangeAsync(customers, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        // 4. Trucks (6 trucks)
        // Keeping trucks used in currently active (Dispatched / InTransit) trips non-overlapping
        var trucks = new List<Truck>
        {
            new()
            {
                PlateNumber = "TRK-1042",
                Model = "Mercedes-Benz Actros 1845",
                CapacityTons = 18.00m,
                Status = TruckStatus.OnTrip,
                PhotoUrl = "/uploads/trucks/trk-1042.png"
            },
            new()
            {
                PlateNumber = "TRK-2089",
                Model = "Volvo FH16",
                CapacityTons = 24.50m,
                Status = TruckStatus.OnTrip,
                PhotoUrl = "/uploads/trucks/trk-2089.png"
            },
            new()
            {
                PlateNumber = "TRK-3110",
                Model = "MAN TGX 18.480",
                CapacityTons = 16.00m,
                Status = TruckStatus.Available,
                PhotoUrl = "/uploads/trucks/trk-3110.png"
            },
            new()
            {
                PlateNumber = "TRK-4155",
                Model = "Scania R500",
                CapacityTons = 22.00m,
                Status = TruckStatus.Available,
                PhotoUrl = "/uploads/trucks/trk-4155.png"
            },
            new()
            {
                PlateNumber = "TRK-5201",
                Model = "Isuzu NPR HD",
                CapacityTons = 6.50m,
                Status = TruckStatus.Available,
                PhotoUrl = "/uploads/trucks/trk-5201.png"
            },
            new()
            {
                PlateNumber = "TRK-6390",
                Model = "Hyundai HD120",
                CapacityTons = 8.50m,
                Status = TruckStatus.Maintenance,
                PhotoUrl = "/uploads/trucks/trk-6390.png"
            }
        };

        await context.Trucks.AddRangeAsync(trucks, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        // 5. Zones (10 zones: 5 Delivery across all 4 customers, 2 Warehouse, 3 Restricted)
        var c0Delivery1 = new Zone
        {
            Customer = customers[0],
            Name = "Levant Hub - Abdoun",
            Type = ZoneType.Delivery,
            Latitude = 31.9515,
            Longitude = 35.9106,
            RadiusMeters = 350
        };
        var c0Delivery2 = new Zone
        {
            Customer = customers[0],
            Name = "Levant Branch - Sweifieh",
            Type = ZoneType.Delivery,
            Latitude = 31.9552,
            Longitude = 35.8758,
            RadiusMeters = 300
        };
        var c1Delivery = new Zone
        {
            Customer = customers[1],
            Name = "Amman Cold Dock - Muwaqqar",
            Type = ZoneType.Delivery,
            Latitude = 31.8152,
            Longitude = 36.1125,
            RadiusMeters = 450
        };
        var c2Delivery = new Zone
        {
            Customer = customers[2],
            Name = "North Industrial Gate - Irbid",
            Type = ZoneType.Delivery,
            Latitude = 32.5556,
            Longitude = 35.8500,
            RadiusMeters = 400
        };
        var c3Delivery = new Zone
        {
            Customer = customers[3],
            Name = "Pharma Depot - Khalda",
            Type = ZoneType.Delivery,
            Latitude = 31.9942,
            Longitude = 35.8495,
            RadiusMeters = 300
        };

        var warehouse1 = new Zone
        {
            Customer = null,
            Name = "Central Dispatch Warehouse - Marka",
            Type = ZoneType.Warehouse,
            Latitude = 31.9720,
            Longitude = 35.9840,
            RadiusMeters = 500
        };
        var warehouse2 = new Zone
        {
            Customer = null,
            Name = "Northern Staging Warehouse - Zarqa",
            Type = ZoneType.Warehouse,
            Latitude = 32.0608,
            Longitude = 36.0942,
            RadiusMeters = 500
        };

        var restricted1 = new Zone
        {
            Customer = null,
            Name = "Restricted Military Perimeter - East",
            Type = ZoneType.Restricted,
            Latitude = 31.9020,
            Longitude = 36.0210,
            RadiusMeters = 600
        };
        var restricted2 = new Zone
        {
            Customer = null,
            Name = "Restricted Downtown Congestion Zone",
            Type = ZoneType.Restricted,
            Latitude = 31.9539,
            Longitude = 35.9300,
            RadiusMeters = 400
        };
        var restricted3 = new Zone
        {
            Customer = null,
            Name = "Restricted Dam Spillway Access",
            Type = ZoneType.Restricted,
            Latitude = 32.2010,
            Longitude = 35.7250,
            RadiusMeters = 550
        };

        var allZones = new List<Zone>
        {
            c0Delivery1, c0Delivery2, c1Delivery, c2Delivery, c3Delivery,
            warehouse1, warehouse2,
            restricted1, restricted2, restricted3
        };
        var customerDeliveryZones = new Dictionary<int, List<Zone>>
        {
            [0] = [c0Delivery1, c0Delivery2],
            [1] = [c1Delivery],
            [2] = [c2Delivery],
            [3] = [c3Delivery]
        };

        await context.Zones.AddRangeAsync(allZones, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);



        var trips = new List<Trip>();
        var stopsToAdd = new List<TripStop>();
        var pingsToAdd = new List<LocationPing>();
        var alertsToAdd = new List<Alert>();
        var notificationsToAdd = new List<Notification>();

        var statusesCycle = new[]
        {
            TripStatus.Completed,
            TripStatus.Completed,
            TripStatus.Completed,
            TripStatus.Delivered,
            TripStatus.Cancelled,
            TripStatus.Planned
        };

        for (int i = 1; i <= 52; i++)
        {
            int customerIdx = (i - 1) % customers.Count;
            var customer = customers[customerIdx];
            var primaryDeliveryZone = customerDeliveryZones[customerIdx][0];
            var secondaryZone = customerDeliveryZones[customerIdx].Count > 1
                ? customerDeliveryZones[customerIdx][1]
                : warehouse1;

            // Spread across the last 30 days; make sure a few trips have PlannedStart today (UTC)
            int dayOffset = i >= 49 ? 0 : (i * 29) / 48;
            var plannedStart = now.Date.AddDays(-dayOffset).AddHours(7).AddMinutes(i * 3);
            var expectedArrival = plannedStart.AddHours(4);

            TripStatus status;
            Truck? assignedTruck = null;
            User? assignedDriver = null;
            DateTime? startedAt = null;
            DateTime? deliveredAt = null;
            DateTime? completedAt = null;
            string? cancelReason = null;

            if (i == 50)
            {
                status = TripStatus.InTransit;
                assignedTruck = trucks[0];
                assignedDriver = drivers[0];
                startedAt = now.AddHours(-1).AddMinutes(-20);
                plannedStart = startedAt.Value.AddMinutes(-15);
                expectedArrival = now.AddHours(2);
            }
            else if (i == 51)
            {
                status = TripStatus.InTransit;
                assignedTruck = trucks[1];
                assignedDriver = drivers[1];
                startedAt = now.AddMinutes(-50);
                plannedStart = startedAt.Value.AddMinutes(-10);
                expectedArrival = now.AddHours(3);
            }
            else if (i == 52)
            {
                status = TripStatus.Dispatched;
                assignedTruck = trucks[2];
                assignedDriver = drivers[2];
                plannedStart = now.AddHours(1);
                expectedArrival = now.AddHours(5);
            }
            else
            {
                status = statusesCycle[(i - 1) % statusesCycle.Length];

                if (status == TripStatus.Planned)
                {
                    assignedTruck = null;
                    assignedDriver = null;
                }
                else if (status == TripStatus.Cancelled)
                {
                    assignedTruck = i % 2 == 0 ? trucks[3] : null;
                    assignedDriver = i % 2 == 0 ? drivers[3] : null;
                    cancelReason = "Customer rescheduled delivery window.";
                }
                else if (status == TripStatus.Delivered)
                {
                    assignedTruck = trucks[i % 5];
                    assignedDriver = drivers[i % drivers.Count];
                    startedAt = plannedStart.AddMinutes(10);
                    // Make most delivered trips on-time so charts show realistic rates
                    deliveredAt = i % 4 == 0
                        ? expectedArrival.AddMinutes(25)
                        : expectedArrival.AddMinutes(-20);
                }
                else // Completed
                {
                    assignedTruck = trucks[i % 5];
                    assignedDriver = drivers[i % drivers.Count];
                    startedAt = plannedStart.AddMinutes(5);
                    deliveredAt = i % 5 == 0
                        ? expectedArrival.AddMinutes(18)
                        : expectedArrival.AddMinutes(-15);
                    completedAt = deliveredAt.Value.AddMinutes(20);
                }
            }

            var trip = new Trip
            {
                Reference = $"TRP-2026-{i:0000}",
                Customer = customer,
                Truck = assignedTruck,
                Driver = assignedDriver,
                CustomerName = customer.Name,
                CustomerPhone = customer.Phone,
                CustomerEmail = customer.Email,
                PlannedStart = plannedStart,
                ExpectedArrival = expectedArrival,
                StartedAt = startedAt,
                DeliveredAt = deliveredAt,
                CompletedAt = completedAt,
                Status = status,
                TrackingToken = GenerateSecureToken(),
                CancelReason = cancelReason
            };

            trips.Add(trip);

            // Stops (at least one Delivery stop per trip)
            bool hasProof = status is TripStatus.Delivered or TripStatus.Completed;
            stopsToAdd.Add(new TripStop
            {
                Trip = trip,
                Zone = primaryDeliveryZone,
                Sequence = 1,
                ArrivedAt = hasProof ? startedAt!.Value.AddHours(1).AddMinutes(15) : null,
                ReceiverName = hasProof ? $"Receiver #{i}" : null,
                PodPhotoUrl = hasProof ? $"/uploads/pod/trip-{i}-stop-1.jpg" : null
            });

            if (i % 2 == 0)
            {
                stopsToAdd.Add(new TripStop
                {
                    Trip = trip,
                    Zone = secondaryZone,
                    Sequence = 2,
                    ArrivedAt = hasProof ? deliveredAt!.Value.AddMinutes(-10) : null,
                    ReceiverName = hasProof ? $"Site Supervisor #{i}" : null,
                    PodPhotoUrl = hasProof ? $"/uploads/pod/trip-{i}-stop-2.jpg" : null
                });
            }

            // Location Pings & Alerts for active and historical trips
            if (status is TripStatus.InTransit or TripStatus.Delivered or TripStatus.Completed)
            {
                var baseTime = startedAt ?? plannedStart;

                for (int p = 0; p < 5; p++)
                {
                    bool triggerSpeed = (i % 3 == 0) && p == 2;
                    bool triggerRestricted = (i % 5 == 0) && p == 3;

                    double lat = primaryDeliveryZone.Latitude + (0.015 * (4 - p));
                    double lng = primaryDeliveryZone.Longitude + (0.012 * (4 - p));
                    double speed = triggerSpeed ? 104.5 : (45.0 + (p * 7.5));

                    if (triggerRestricted)
                    {
                        lat = restricted1.Latitude;
                        lng = restricted1.Longitude;
                    }

                    var pingTime = baseTime.AddMinutes(p * 12);

                    pingsToAdd.Add(new LocationPing
                    {
                        Trip = trip,
                        Latitude = lat,
                        Longitude = lng,
                        SpeedKmh = speed,
                        RecordedAt = pingTime
                    });

                    if (triggerSpeed)
                    {
                        var alertStatus = status == TripStatus.InTransit && i == 50
                            ? AlertStatus.Open
                            : (i % 2 == 0 ? AlertStatus.Resolved : AlertStatus.Acknowledged);

                        alertsToAdd.Add(new Alert
                        {
                            Trip = trip,
                            Type = AlertType.Speeding,
                            Message = $"Speed limit exceeded: {speed:F1} km/h on {trip.Reference}",
                            Latitude = lat,
                            Longitude = lng,
                            Status = alertStatus,
                            CreatedAt = pingTime,
                            HandledBy = alertStatus == AlertStatus.Open ? null : dispatcher1,
                            ResolutionNote = alertStatus == AlertStatus.Resolved
                                ? "Contacted driver; speed reduced below 85 km/h."
                                : null
                        });
                    }

                    if (triggerRestricted)
                    {
                        var alertStatus = status == TripStatus.InTransit && i == 51
                            ? AlertStatus.Open
                            : AlertStatus.Resolved;

                        alertsToAdd.Add(new Alert
                        {
                            Trip = trip,
                            Type = AlertType.RestrictedZone,
                            Message = $"Truck entered {restricted1.Name} during {trip.Reference}",
                            Latitude = lat,
                            Longitude = lng,
                            Status = alertStatus,
                            CreatedAt = pingTime,
                            HandledBy = alertStatus == AlertStatus.Open ? null : dispatcher2,
                            ResolutionNote = alertStatus == AlertStatus.Resolved
                                ? "Truck rerouted outside restricted perimeter."
                                : null
                        });
                    }
                }
            }

            // Sample In-App Notifications
            if (assignedDriver is not null && i >= 45)
            {
                notificationsToAdd.Add(new Notification
                {
                    User = assignedDriver,
                    Title = $"Trip Assigned: {trip.Reference}",
                    Message = $"You have been assigned to trip {trip.Reference} for {customer.Name}.",
                    Link = $"/trips/{i}",
                    IsRead = i < 50,
                    CreatedAt = plannedStart.AddMinutes(-20)
                });
            }

            if (i >= 48)
            {
                notificationsToAdd.Add(new Notification
                {
                    User = dispatcher1,
                    Title = $"Trip Status: {status}",
                    Message = $"Trip {trip.Reference} ({customer.Name}) is currently {status}.",
                    Link = $"/trips/{i}",
                    IsRead = false,
                    CreatedAt = now.AddHours(-i + 45)
                });
            }
        }

        await context.Trips.AddRangeAsync(trips, cancellationToken);
        await context.TripStops.AddRangeAsync(stopsToAdd, cancellationToken);
        await context.LocationPings.AddRangeAsync(pingsToAdd, cancellationToken);
        await context.Alerts.AddRangeAsync(alertsToAdd, cancellationToken);
        await context.Notifications.AddRangeAsync(notificationsToAdd, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    private static string GenerateSecureToken()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
    }

    private static string HashPassword(string plainPassword)
    {
        return BCrypt.Net.BCrypt.HashPassword(
            plainPassword,
            workFactor: 12);
    }
}