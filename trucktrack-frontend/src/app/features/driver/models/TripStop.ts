import { TripStatus } from './trip.model';

export interface TripStop {
  zoneId: number;
  zoneName: string;
  zoneType: 'Delivery' | 'Warehouse';
  latitude: number;
  longitude: number;
  radiusMeters: number;
  sequence: number;
  arrivedAt: string | null;
  receiverName: string | null;
  podPhotoUrl: string | null;
}

export interface TripDetails {
  id: number;
  reference: string;
  status: TripStatus;
  customerId: number;
  customerName: string;
  customerPhone: string | null;
  customerEmail: string | null;
  plannedStart: string;
  expectedArrival: string;
  startedAt: string | null;
  deliveredAt: string | null;
  completedAt: string | null;
  cancelReason: string | null;
  truckId: number | null;
  truckPlateNumber: string | null;
  driverId: number | null;
  driverName: string | null;
  trackingToken: string | null;
  stops: TripStop[];
}

export interface PodResponse {
  tripId: number;
  zoneId: number;
  receiverName: string;
  podPhotoUrl: string;
  tripStatus: TripStatus;
}

export interface DriverTripStatus {
  id: number;
  status: TripStatus;
  startedAt: string | null;
  deliveredAt: string | null;
}