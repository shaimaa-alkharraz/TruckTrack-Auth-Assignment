export type TripStatus = 'Planned' | 'Dispatched' | 'InTransit' | 'Delivered' | 'Completed' | 'Cancelled';
export type ZoneType = 'Delivery' | 'Warehouse' | 'Restricted';

export interface PageResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface TripListItem {
  id: number;
  reference: string;
  customerName: string;
  status: TripStatus;
  plannedStart: string;
  expectedArrival: string;
  truckId: number | null;
  truckPlate: string | null;
  driverId: number | null;
  driverName: string | null;
}

export interface TripStop {
  zoneId: number;
  zoneName: string;
  zoneType: ZoneType;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  sequence: number;
  arrivedAt: string | null;
  receiverName: string | null;
  podPhotoUrl: string | null;
}

export interface TripDetails extends Omit<TripListItem, 'truckPlate'> {
  customerId: number;
  customerPhone: string;
  customerEmail: string;
  startedAt: string | null;
  deliveredAt: string | null;
  completedAt: string | null;
  cancelReason: string | null;
  truckPlateNumber: string | null;
  trackingToken: string;
  stops: TripStop[];
}

export interface CustomerOption { id: number; name: string; phone: string; email: string; isActive: boolean; }
export interface ZoneOption { id: number; customerId: number | null; name: string; type: ZoneType; latitude: number; longitude: number; radiusMeters: number; }
export interface TruckOption { id: number; plateNumber: string; model: string; capacityTons: number; status: 'Available' | 'OnTrip' | 'Maintenance'; }
export interface DriverOption { id: number; fullName: string; phoneNumber: string; licenceExpiry: string | null; }
export interface RoutePoint { latitude: number; longitude: number; speedKmh: number; recordedAt: string; }
export interface TripAlert { id: number; tripId: number; type: string; message: string; latitude: number; longitude: number; status: string; createdAt: string; }

export interface CreateTripRequest {
  customerId: number;
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  reference: string;
  plannedStart: string;
  expectedArrival: string;
  stops: Array<{ zoneId: number }>;
}

export interface TripListQuery {
  page: number; pageSize: number; search: string; sortBy: string; sortDir: 'asc' | 'desc';
  status?: TripStatus | '';
  customerId?: number | '';
  driverId?: number | '';
  truckId?: number | '';
  from?: string;
  to?: string;
}
