import { DatePipe } from '@angular/common';
import { AfterViewInit, Component, DestroyRef, ElementRef, OnDestroy, ViewChild, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import * as L from 'leaflet';
import { catchError, forkJoin, of } from 'rxjs';
import { AuthService } from '../../../../core/auth/auth.service';
import { DriverOption, RoutePoint, TripAlert, TripDetails, TripStatus, TruckOption } from '../../trip.models';
import { TripsApiService, tripsError } from '../../trips-api.service';

@Component({
  selector: 'app-trip-details', standalone: true, imports: [DatePipe, FormsModule, RouterLink],
  templateUrl: './trip-details.html', styleUrl: './trip-details.scss'
})
export class TripDetailsPage implements AfterViewInit, OnDestroy {
  private mapElement?: HTMLDivElement;

@ViewChild('mapHost')
set mapHost(ref: ElementRef<HTMLDivElement> | undefined) {
  this.mapElement = ref?.nativeElement;
  if (this.mapElement) this.ensureMap();
} 
 private readonly api = inject(TripsApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private map?: L.Map;
  private mapLayer?: L.LayerGroup;
  readonly trip = signal<TripDetails | null>(null);
  readonly gps = signal<RoutePoint[]>([]);
  readonly alerts = signal<TripAlert[]>([]);
  readonly loading = signal(true);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly actionError = signal('');
  readonly assignOpen = signal(false);
  readonly cancelOpen = signal(false);
  readonly trucks = signal<TruckOption[]>([]);
  readonly drivers = signal<DriverOption[]>([]);
  selectedTruckId: number | null = null;
  selectedDriverId: number | null = null;
  cancelReason = '';
  private readonly tripId = Number(this.route.snapshot.paramMap.get('id'));
  readonly isManager = ['admin', 'dispatcher'].includes(this.auth.activeSession()?.user.role ?? '');
  readonly steps: TripStatus[] = ['Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed'];

  constructor() { this.load(); }
  ngAfterViewInit(): void { this.ensureMap(); }
  ngOnDestroy(): void { this.map?.remove(); }

  load(): void {
    this.loading.set(true); this.error.set('');
    const sub = forkJoin({ trip: this.api.get(this.tripId), gps: this.api.route(this.tripId).pipe(catchError(() => of([]))), alerts: this.api.alerts(this.tripId).pipe(catchError(() => of([]))) }).subscribe({
      next: value => { this.trip.set(value.trip); this.gps.set(value.gps); this.alerts.set(value.alerts); this.loading.set(false); this.drawMap(); },
      error: err => { this.error.set(tripsError(err)); this.loading.set(false); }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
  statusClass(status: TripStatus): string {
    return ({ Planned: 'blue', Dispatched: 'amber', InTransit: 'green', Delivered: 'green', Completed: 'gray', Cancelled: 'red' } as Record<TripStatus, string>)[status] ?? 'gray';
  }
  stepDone(step: TripStatus): boolean {
    const trip = this.trip();
    return !!trip && trip.status !== 'Cancelled' && this.steps.indexOf(trip.status) >= this.steps.indexOf(step);
  }
  openAssign(): void {
    this.actionError.set(''); this.assignOpen.set(true);
    const sub = forkJoin({ trucks: this.api.availableTrucks(), drivers: this.api.activeDrivers() }).subscribe({
      next: value => { this.trucks.set(value.trucks); this.drivers.set(value.drivers); this.selectedTruckId = this.trip()?.truckId ?? null; this.selectedDriverId = this.trip()?.driverId ?? null; },
      error: err => this.actionError.set(tripsError(err))
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
  assign(): void {
    if (!this.selectedTruckId || !this.selectedDriverId) { this.actionError.set('Choose an available truck and an active driver.'); return; }
    this.runAction(this.api.assign(this.tripId, this.selectedTruckId, this.selectedDriverId), () => this.assignOpen.set(false));
  }
  dispatch(): void { this.runAction(this.api.dispatch(this.tripId)); }
  cancel(): void {
    const reason = this.cancelReason.trim();
    if (!reason || reason.length > 500) { this.actionError.set('Enter a cancellation reason (up to 500 characters).'); return; }
    this.runAction(this.api.cancel(this.tripId, reason), () => { this.cancelOpen.set(false); this.cancelReason = ''; });
  }
  complete(): void { this.runAction(this.api.complete(this.tripId)); }
  private runAction(request: import('rxjs').Observable<TripDetails>, onSuccess?: () => void): void {
    this.busy.set(true); this.actionError.set('');
    const sub = request.subscribe({
      next: trip => { this.trip.set(trip); this.busy.set(false); onSuccess?.(); this.loadRouteOnly(); },
      error: err => { this.actionError.set(tripsError(err)); this.busy.set(false); if ((err as { status?: number })?.status === 409) this.load(); }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
  private loadRouteOnly(): void {
    const sub = this.api.route(this.tripId).pipe(catchError(() => of([]))).subscribe(points => { this.gps.set(points); this.drawMap(); });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
  private ensureMap(): void {
  if (!this.mapElement || this.map || typeof window === 'undefined') return;

  this.map = L.map(this.mapElement, {
    zoomControl: true,
    scrollWheelZoom: false
  }).setView([31.95, 35.91], 7);
   L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19, attribution: '&copy; OpenStreetMap contributors'
    }).addTo(this.map);
    this.mapLayer = L.layerGroup().addTo(this.map);
    this.drawMap();
  }
  private drawMap(): void {
    if (!this.map || !this.mapLayer) return;
    this.mapLayer.clearLayers();
    const trip = this.trip();
    if (!trip) return;
    const points: L.LatLngExpression[] = [];
    for (const stop of [...trip.stops].sort((a, b) => a.sequence - b.sequence)) {
      const position: L.LatLngExpression = [stop.latitude, stop.longitude];
      points.push(position);
      L.circleMarker(position, { radius: 8, color: stop.zoneType === 'Delivery' ? '#19e5ca' : '#43adf5', fillColor: '#0b2530', fillOpacity: 1, weight: 3 })
        .bindPopup(`<strong>${stop.sequence}. ${this.escapeHtml(stop.zoneName)}</strong><br>${stop.zoneType}${stop.arrivedAt ? `<br>Arrived ${new Date(stop.arrivedAt).toLocaleString()}` : ''}`)
        .addTo(this.mapLayer);
    }
    const gpsPoints: L.LatLngExpression[] = this.gps().map(point => [point.latitude, point.longitude]);
    for (const alert of this.alerts()) {
      const position: L.LatLngExpression = [alert.latitude, alert.longitude];
      L.circleMarker(position, { radius: 7, color: '#ff6a79', fillColor: '#ff6a79', fillOpacity: .85, weight: 2 })
        .bindPopup(`<strong>${this.escapeHtml(alert.type)}</strong><br>${this.escapeHtml(alert.message)}<br>${new Date(alert.createdAt).toLocaleString()}`)
        .addTo(this.mapLayer);
    }
    if (gpsPoints.length > 1) L.polyline(gpsPoints, { color: '#19e5ca', weight: 4, opacity: .85, className: 'trip-route-line' }).addTo(this.mapLayer);
    if (points.length > 1) L.polyline(points, { color: '#43adf5', weight: 2, opacity: .55, dashArray: '5 7' }).addTo(this.mapLayer);
    const alertPoints: L.LatLngExpression[] = this.alerts().map(alert => [alert.latitude, alert.longitude]);
    const bounds = L.latLngBounds([...points, ...gpsPoints, ...alertPoints]);
    if (bounds.isValid()) this.map.fitBounds(bounds.pad(.18));
    else this.map.setView([31.95, 35.91], 7);
    queueMicrotask(() => this.map?.invalidateSize());
  }
  private escapeHtml(value: string): string { return value.replace(/[&<>"']/g, char => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[char]!); }
}
