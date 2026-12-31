import { Component, computed, effect, ElementRef, inject, signal, viewChild } from '@angular/core';
import { DriverService } from '../../services/driver.service';
import { RoutePoint } from '../../models/route-point.model';
import { DatePipe } from '@angular/common';
import * as L from 'leaflet';
import { RouterLink } from '@angular/router';
import { TripDetails } from '../../models/TripStop';
import { forkJoin, of, Subscription, switchMap, timer } from 'rxjs';
import { TripStatus } from '../../models/trip.model';
import { isValidDate } from 'rxjs/internal/util/isDate';


const byTime = (a: RoutePoint, b: RoutePoint) =>
  new Date(a.recordedAt).getTime() - new Date(b.recordedAt).getTime();

const isValid = (p: RoutePoint) => !(p.latitude === 0 && p.longitude === 0);

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-driver-tracking',
  templateUrl: './driver-tracking.html',
   styles: [`
    .map-box { height: 420px; margin: 0 18px 14px; border-radius: 12px; overflow: hidden; border: 1px solid #22384a; }
    /* optional: darken the map tiles to match the dark theme */
    :host ::ng-deep .leaflet-tile-pane { filter: invert(1) hue-rotate(180deg) brightness(.85) contrast(.9); }
    .live { display: flex; gap: 28px; flex-wrap: wrap; padding: 0 18px 18px; }
    .live small { display: block; margin-bottom: 4px; }
    .stop { display: flex; align-items: center; gap: 12px; padding: 10px 18px; border-top: 1px solid #223647; }
    .stopnum {
      width: 28px; height: 28px; border-radius: 50%; display: grid; place-items: center;
      background: #142537; border: 1px solid #22384a; font-size: 12px; font-weight: 600;
    }
    .stopnum.done { background: #103a38; border-color: #28524e; color: #4fe7a4; }
  `],
})
export class DriverTracking {
  private driverService= inject(DriverService);
  private mapEl = viewChild<ElementRef<HTMLDivElement>>('mapEl');

  trip = signal<TripDetails | null>(null);
  points = signal<RoutePoint[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  latest = computed(() => {
    const p = this.points();
    return p.length ? p[p.length - 1] : null;
  });

  private map?: L.Map;
  private routeLine?: L.Polyline;
  private truckMarker?: L.CircleMarker;
  private fitted = false;
  private pollSub?: Subscription;

  constructor() {
    // create the map once the <div #mapEl> exists and the trip is loaded
    effect(() => {
      const el = this.mapEl()?.nativeElement;
      const trip = this.trip();
      if (el && trip && !this.map) this.initMap(el, trip);
    });

    // redraw the route and truck whenever new points arrive
    effect(() => {
      this.points();
      this.drawRoute();
    });
  }

  ngOnInit(): void {
    this.driverService
      .getCurrentTrip()
      .pipe(
        switchMap((t) =>
          t
            ? forkJoin({
                details: this.driverService.getTripById(t.id),
                route: this.driverService.getRoute(t.id),
              })
            : of(null)
        )
      )
      .subscribe({
        next: (res) => {
          if (res) {
            this.trip.set(res.details);
            this.points.set(res.route.filter(isValid).sort(byTime));
            this.startPolling(res.details.id);
          }
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load tracking information.');
          this.loading.set(false);
        },
      });
  }

  ngOnDestroy(): void {
    this.pollSub?.unsubscribe();
    this.map?.remove();
  }

  // refresh every 10 seconds (SignalR can replace this later)
  private startPolling(tripId: number): void {
    this.pollSub = timer(10_000, 10_000)
      .pipe(
        switchMap(() =>
          forkJoin({
            details: this.driverService.getTripById(tripId),
            route: this.driverService.getRoute(tripId),
          })
        )
      )
      .subscribe({
        next: (res) => {
          this.trip.set(res.details);
          this.points.set([...res.route].sort(byTime));
        },
        error: () => {}, // keep the last data and try again on the next tick
      });
  }

  private initMap(el: HTMLElement, trip: TripDetails): void {
    const first = trip.stops[0];
    this.map = L.map(el).setView(first ? [first.latitude, first.longitude] : [31.95, 35.93], 12);

    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '© OpenStreetMap contributors',
    }).addTo(this.map);

    // each stop is a circle with the zone radius
    for (const s of trip.stops) {
  L.circle([s.latitude, s.longitude], {
    radius: s.radiusMeters,
    color: s.zoneType === 'Delivery' ? '#ffc46c' : '#43adf5',
    weight: 2,
    fillOpacity: 0.15,
  })
    .addTo(this.map)
    .bindTooltip(`${s.sequence}. ${s.zoneName}`, { permanent: false, direction: 'top' });
}

    this.routeLine = L.polyline([], { color: '#19e5ca', weight: 4 }).addTo(this.map);

    if (trip.stops.length) {
      this.map.fitBounds(L.latLngBounds(trip.stops.map((s) => [s.latitude, s.longitude] as [number, number])), {
        padding: [40, 40],
      });
    }

    this.drawRoute();
  }

  private drawRoute(): void {
    if (!this.map || !this.routeLine) return;

    const pts = this.points();
    if (!pts.length) return;

    const latlngs = pts.map((p) => [p.latitude, p.longitude] as [number, number]);
    this.routeLine.setLatLngs(latlngs);

    const last = latlngs[latlngs.length - 1];
    if (!this.truckMarker) {
     this.truckMarker = L.circleMarker(last, {
  radius: 9, color: '#19e5ca', weight: 4, fillColor: '#ffffff', fillOpacity: 1,
}).addTo(this.map);
    } else {
      this.truckMarker.setLatLng(last);
    }

    // zoom to the truck the first time it appears
    if (!this.fitted) {
      this.map.setView(last, 14);
      this.fitted = true;
    }
  }

  statusClass(status: TripStatus): string {
    switch (status) {
      case 'Cancelled':  return 'red';
      case 'Planned':    return 'amber';
      case 'Dispatched': return 'blue';
      case 'Completed':  return 'gray';
      default:           return '';
    }
  }
}
