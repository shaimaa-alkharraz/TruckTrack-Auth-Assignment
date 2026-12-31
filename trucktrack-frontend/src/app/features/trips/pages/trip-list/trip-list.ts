import { DatePipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { CustomerOption, DriverOption, TruckOption } from '../../trip.models';
import { TripsApiService, tripsError } from '../../trips-api.service';
import { PageResult, TripListItem, TripListQuery, TripStatus } from '../../trip.models';

@Component({
  selector: 'app-trip-list', standalone: true, imports: [DatePipe, FormsModule, RouterLink],
  templateUrl: './trip-list.html', styleUrl: './trip-list.scss'
})
export class TripListPage {
  private readonly api = inject(TripsApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly statuses: TripStatus[] = ['Planned', 'Dispatched', 'InTransit', 'Delivered', 'Completed', 'Cancelled'];
  readonly customers = signal<CustomerOption[]>([]);
  readonly drivers = signal<DriverOption[]>([]);
  readonly trucks = signal<TruckOption[]>([]);
  readonly rows = signal<TripListItem[]>([]);
  readonly page = signal(1);
  readonly pageSize = 10;
  readonly totalCount = signal(0);
  readonly totalPages = signal(0);
  readonly loading = signal(false);
  readonly error = signal('');
  search = '';
  status: TripStatus | '' = '';
  customerId: number | '' = '';
  driverId: number | '' = '';
  truckId: number | '' = '';
  from = '';
  to = '';
  sortBy = 'plannedStart';
  sortDir: 'asc' | 'desc' = 'desc';

  constructor() {
    this.load();
    const sub = forkJoin({ customers: this.api.customers(), drivers: this.api.activeDrivers(), trucks: this.api.trucks() }).subscribe({
      next: value => { this.customers.set(value.customers); this.drivers.set(value.drivers); this.trucks.set(value.trucks); },
      error: () => { /* The list remains usable if an optional filter source is unavailable. */ }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }

  load(page = this.page()): void {
    this.page.set(page);
    this.loading.set(true);
    this.error.set('');
    const query: TripListQuery = {
      page, pageSize: this.pageSize, search: this.search,
      status: this.status, customerId: this.customerId, driverId: this.driverId, truckId: this.truckId,
      from: this.from || undefined, to: this.to || undefined,
      sortBy: this.sortBy, sortDir: this.sortDir
    };
    const sub = this.api.list(query).subscribe({
      next: result => { this.rows.set(result.items); this.totalCount.set(result.totalCount); this.totalPages.set(result.totalPages); this.loading.set(false); },
      error: err => { this.error.set(tripsError(err)); this.loading.set(false); }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }

  sort(field: string): void {
    this.sortDir = this.sortBy === field && this.sortDir === 'asc' ? 'desc' : 'asc';
    this.sortBy = field;
    this.load(1);
  }
  sortMark(field: string): string { return this.sortBy === field ? (this.sortDir === 'asc' ? ' ↑' : ' ↓') : ''; }
  statusClass(status: TripStatus): string {
    return ({ Planned: 'blue', Dispatched: 'amber', InTransit: 'green', Delivered: 'green', Completed: 'gray', Cancelled: 'red' } as Record<TripStatus, string>)[status] ?? 'gray';
  }
  previous(): void { if (this.page() > 1) this.load(this.page() - 1); }
  next(): void { if (this.page() < this.totalPages()) this.load(this.page() + 1); }
}
