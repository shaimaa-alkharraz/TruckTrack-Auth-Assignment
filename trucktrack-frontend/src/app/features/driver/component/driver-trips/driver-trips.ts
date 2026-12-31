import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';

import { DriverService } from '../../services/driver.service';
import { Trip, TripStatus } from '../../models/trip.model';
import { Pagination } from '../../shared-temp/pagination';

@Component({
  selector: 'app-driver-trips',
  imports: [DatePipe, RouterLink, Pagination],
  templateUrl: './driver-trips.html',
  styleUrl: './driver-trips.scss',
})
export class DriverTrips implements OnInit {
  private driverService = inject(DriverService);

  readonly pageSize = 10;

  trips = signal<Trip[]>([]);
  page = signal(1);
  totalPages = signal(1);
  totalCount = signal(0);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.load(1);
  }

  load(page: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.driverService.getMyTrips(page, this.pageSize).subscribe({
      next: (result) => {
        this.trips.set(result.items);
        this.page.set(result.page);
        this.totalPages.set(result.totalPages);
        this.totalCount.set(result.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load your trips. Please try again.');
        this.loading.set(false);
      },
    });
  }

  statusClass(status: TripStatus): string {
    switch (status) {
      case 'Cancelled':  return 'red';
      case 'Planned':    return 'amber';
      case 'Dispatched': return 'blue';
      case 'Completed':  return 'gray';
      default:           return '';   // InTransit, Delivered
    }
  }
}