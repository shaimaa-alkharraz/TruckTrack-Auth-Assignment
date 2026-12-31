import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { NavigationIcon } from '../../../../shared/components/navigation-icon';
import { DriverService } from '../../services/driver.service';
import { DriverDashboardStats } from '../../models/driver-dashboard.model';
import { Trip, TripStatus } from '../../models/trip.model';

@Component({
  selector: 'app-driver-dashboard',
  imports: [DatePipe, RouterLink, NavigationIcon],
  templateUrl: './driver-dashboard.html',
})
export class DriverDashboard implements OnInit {
  private driverService = inject(DriverService);

  stats = signal<DriverDashboardStats | null>(null);
  currentTrip = signal<Trip | null>(null);
  tripLoading = signal(true);
  tripError = signal(false);

  metrics = computed(() => {
    const s = this.stats();
    return [
      { label: 'Trips this month', icon: 'route', value: s ? String(s.tripsThisMonth) : '—' },
      { label: 'On-time rate',     icon: 'clock', value: s ? `${s.onTimeRate}%` : '—' },
      { label: 'My alerts',        icon: 'warn',  value: s ? String(s.alertsCount) : '—' },
    ];
  });

  ngOnInit(): void {
    // two independent requests, so one failing doesn't block the other
    this.driverService.getDashboard().subscribe({
      next: (stats) => this.stats.set(stats),
      error: () => this.stats.set(null),
    });

    this.driverService.getCurrentTrip().subscribe({
      next: (trip) => {
        this.currentTrip.set(trip);
        this.tripLoading.set(false);
      },
      error: () => {
        this.tripError.set(true);
        this.tripLoading.set(false);
      },
    });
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