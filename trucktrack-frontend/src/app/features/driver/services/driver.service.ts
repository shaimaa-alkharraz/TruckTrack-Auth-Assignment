import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { PagedResult } from '../shared-temp/paged-result.model';
import { Trip, TripStatus } from '../models/trip.model';
import { map, Observable, of, switchMap } from 'rxjs';
import { DriverTripStatus, PodResponse, TripDetails } from '../models/TripStop';
import { DriverDashboardStats } from '../models/driver-dashboard.model';
import { RoutePoint } from '../models/route-point.model';
import { environment } from '../../../../environments/environment';

@Service()
export class DriverService {
    private http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/trips`;

   getMyTrips(page = 1, pageSize = 10): Observable<PagedResult<Trip>> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<PagedResult<Trip>>(`${this.baseUrl}/my`, { params });
  }


  getTripById(id: number): Observable<TripDetails> {
  return this.http.get<TripDetails>(`${this.baseUrl}/${id}`);
 }

 startTrip(id: number): Observable<DriverTripStatus> {
  return this.http.post<DriverTripStatus>(`${environment.apiUrl}/driver/trips/${id}/start`, {});
}

submitPod(id: number, zoneId: number, receiverName: string, photo: File): Observable<PodResponse> {
  const body = new FormData();
  body.append('receiverName', receiverName);
  body.append('photo', photo);

  return this.http.post<PodResponse>(
    `${environment.apiUrl}/driver/trips/${id}/stops/${zoneId}/pod`,
    body
  );
}

getDashboard(): Observable<DriverDashboardStats> {
  return this.http.get<DriverDashboardStats>(`${environment.apiUrl}/dashboard/driver`);
}

// the active trip: InTransit first, otherwise Dispatched, otherwise null
getCurrentTrip(): Observable<Trip | null> {
  return this.firstTripWithStatus('InTransit').pipe(
    switchMap((trip) => (trip ? of(trip) : this.firstTripWithStatus('Dispatched')))
  );
}

private firstTripWithStatus(status: TripStatus): Observable<Trip | null> {
  const params = new HttpParams()
    .set('Status', status)
    .set('page', 1)
    .set('pageSize', 1);

  return this.http
    .get<PagedResult<Trip>>(`${this.baseUrl}/my`, { params })
    .pipe(map((result) => result.items[0] ?? null));
}

getRoute(tripId: number): Observable<RoutePoint[]> {
  return this.http.get<RoutePoint[]>(`${this.baseUrl}/${tripId}/route`);
}
}
