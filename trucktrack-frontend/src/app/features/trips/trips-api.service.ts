import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { EMPTY, Observable, expand, map, toArray } from 'rxjs';
import {
  CreateTripRequest, CustomerOption, DriverOption, PageResult, RoutePoint, TripAlert,
  TripDetails, TripListItem, TripListQuery, TruckOption, ZoneOption
} from './trip.models';
import { environment } from '../../../environments/environment';

function record(value: unknown): Record<string, unknown> {
  if (!value || typeof value !== 'object' || Array.isArray(value)) throw new Error('Unexpected API response. Check the TruckTrack DTO in Swagger.');
  return value as Record<string, unknown>;
}
function arrayOrPage<T>(value: unknown): PageResult<T> {
  const data = Array.isArray(value) ? { items: value, page: 1, pageSize: value.length, totalCount: value.length, totalPages: 1 } : record(value);
  if (!Array.isArray(data['items'])) throw new Error('Unexpected paged API response. Check Swagger.');
  return data as unknown as PageResult<T>;
}

@Injectable({ providedIn: 'root' })
export class TripsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  private allPages<T>(loadPage: (page: number) => Observable<PageResult<T>>): Observable<T[]> {
    return loadPage(1).pipe(
      expand(result => result.page < result.totalPages ? loadPage(result.page + 1) : EMPTY),
      toArray(), map(results => results.flatMap(result => result.items))
    );
  }

  list(query: TripListQuery): Observable<PageResult<TripListItem>> {
    let params = new HttpParams()
      .set('page', query.page).set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy).set('sortDir', query.sortDir);
    if (query.search.trim()) params = params.set('search', query.search.trim());
    if (query.status) params = params.set('status', query.status);
    if (query.customerId) params = params.set('customerId', query.customerId);
    if (query.driverId) params = params.set('driverId', query.driverId);
    if (query.truckId) params = params.set('truckId', query.truckId);
    if (query.from) params = params.set('from', query.from);
    if (query.to) params = params.set('to', query.to);
    return this.http.get<unknown>(`${this.baseUrl}/trips`, { params }).pipe(map(arrayOrPage<TripListItem>));
  }

  get(id: number): Observable<TripDetails> { return this.http.get<TripDetails>(`${this.baseUrl}/trips/${id}`); }
  create(body: CreateTripRequest): Observable<TripDetails> { return this.http.post<TripDetails>(`${this.baseUrl}/trips`, body); }
  assign(id: number, truckId: number, driverId: number): Observable<TripDetails> {
    return this.http.put<TripDetails>(`${this.baseUrl}/trips/${id}/assign`, { truckId, driverId });
  }
  dispatch(id: number): Observable<TripDetails> { return this.http.put<TripDetails>(`${this.baseUrl}/trips/${id}/dispatch`, {}); }
  cancel(id: number, reason: string): Observable<TripDetails> { return this.http.put<TripDetails>(`${this.baseUrl}/trips/${id}/cancel`, { reason }); }
  complete(id: number): Observable<TripDetails> { return this.http.put<TripDetails>(`${this.baseUrl}/trips/${id}/complete`, {}); }
  route(id: number): Observable<RoutePoint[]> { return this.http.get<RoutePoint[]>(`${this.baseUrl}/trips/${id}/route`); }
  alerts(id: number): Observable<TripAlert[]> {
    const params = new HttpParams().set('tripId', id).set('page', 1).set('pageSize', 50).set('sortBy', 'createdAt').set('sortDir', 'desc');
    return this.http.get<unknown>(`${this.baseUrl}/alerts`, { params }).pipe(map(value => arrayOrPage<TripAlert>(value).items));
  }

  customers(search = ''): Observable<CustomerOption[]> {
    return this.allPages(page => {
      let params = new HttpParams().set('page', page).set('pageSize', 100).set('isActive', true).set('sortBy', 'name').set('sortDir', 'asc');
      if (search.trim()) params = params.set('search', search.trim());
      return this.http.get<unknown>(`${this.baseUrl}/customers`, { params }).pipe(map(arrayOrPage<CustomerOption>));
    });
  }
  zones(): Observable<ZoneOption[]> {
    return this.allPages(page => {
      const params = new HttpParams().set('page', page).set('pageSize', 100);
      return this.http.get<unknown>(`${this.baseUrl}/zones`, { params }).pipe(map(arrayOrPage<ZoneOption>));
    });
  }
  availableTrucks(): Observable<TruckOption[]> {
    return this.http.get<unknown>(`${this.baseUrl}/trucks/available`).pipe(map(value => {
      if (!Array.isArray(value)) throw new Error('Unexpected available trucks response. Check Swagger.');
      return value as TruckOption[];
    }));
  }
  trucks(): Observable<TruckOption[]> {
    return this.allPages(page => {
      const params = new HttpParams().set('page', page).set('pageSize', 100).set('sortBy', 'plateNumber').set('sortDir', 'asc');
      return this.http.get<unknown>(`${this.baseUrl}/trucks`, { params }).pipe(map(arrayOrPage<TruckOption>));
    });
  }
  activeDrivers(): Observable<DriverOption[]> {
    return this.http.get<unknown>(`${this.baseUrl}/users/drivers`).pipe(map(value => {
      if (!Array.isArray(value)) throw new Error('Unexpected active drivers response. Check Swagger.');
      return value as DriverOption[];
    }));
  }
  exportReport(from: string, to: string, format: 'xlsx' | 'pdf'): Observable<{ blob: Blob; fileName: string }> {
    const params = new HttpParams().set('from', from).set('to', to).set('format', format);
    return this.http.get(`${this.baseUrl}/reports/trips`, { params, responseType: 'blob', observe: 'response' }).pipe(map(response => {
      const disposition = response.headers.get('content-disposition') ?? '';
      const match = /filename\*?=(?:UTF-8''|\")?([^\";]+)/i.exec(disposition);
      return { blob: response.body ?? new Blob(), fileName: match?.[1] ? decodeURIComponent(match[1].replace(/"/g, '')) : `trips-${from}-${to}.${format}` };
    }));
  }
}

export function tripsError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const body = error.error;
    if (body instanceof Blob) return error.status === 409 ? 'The trip changed or the truck/driver is no longer available. Refresh and try again.' : `Request failed (${error.status}).`;
    if (body && typeof body === 'object') {
      const data = body as Record<string, unknown>;
      if (typeof data['detail'] === 'string') return data['detail'];
      if (typeof data['title'] === 'string') return data['title'];
      const errors = data['errors'];
      if (errors && typeof errors === 'object') return Object.values(errors).flat().filter(x => typeof x === 'string').join(' ');
    }
    if (error.status === 409) return 'The trip or its assignment changed. Refresh and try again.';
    if (error.status === 400) return 'Check the trip details and business rules, then try again.';
    if (error.status === 403) return 'Your account does not have permission for this action.';
    if (error.status === 0 || error.status >= 500) return 'Cannot complete the request. Check the API connection and try again.';
    return `Request failed (${error.status}).`;
  }
  return error instanceof Error ? error.message : 'Something went wrong.';
}
