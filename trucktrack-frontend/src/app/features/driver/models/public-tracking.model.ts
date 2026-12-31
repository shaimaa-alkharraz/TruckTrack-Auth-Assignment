import { TripStatus } from "./trip.model";

export interface PublicStop {
  sequence: number;
  zoneName: string;
  zoneType: string;
  arrivedAt: string | null;
}

export interface PublicTrackingInfo {
  status: TripStatus;
  expectedArrival: string;
  stops: PublicStop[];
  lastLatitude: number | null;
  lastLongitude: number | null;
}