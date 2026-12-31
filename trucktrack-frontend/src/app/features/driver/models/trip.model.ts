export type TripStatus =
  | 'Planned'
  | 'Dispatched'
  | 'InTransit'
  | 'Delivered'
  | 'Completed'
  | 'Cancelled';

export interface Trip {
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


