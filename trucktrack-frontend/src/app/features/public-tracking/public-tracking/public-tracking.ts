import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PublicTrackingService } from '../services/public-tracking.service';
import { PublicTrackingInfo } from '../../driver/models/public-tracking.model';
import { TripStatus } from '../../driver/models/trip.model';
import { DatePipe, DecimalPipe } from '@angular/common';

@Component({
  imports: [DatePipe, DecimalPipe],
  selector: 'app-public-tracking',
  templateUrl: './public-tracking.html',
  styles:[
    `.wrap { max-width: 720px; margin: 0 auto; padding: 24px 16px 40px; }
    .notice { font-size: 12px; color: #8da6ba; margin-bottom: 18px; }
    .block { padding: 0 18px 18px; }
    .stop { display: flex; align-items: center; gap: 12px; padding: 10px 18px; border-top: 1px solid #223647; }
    .stopnum {
      width: 28px; height: 28px; border-radius: 50%; display: grid; place-items: center;
      background: #142537; border: 1px solid #22384a; font-size: 12px; font-weight: 600;
    }
    .stopnum.done { background: #103a38; border-color: #28524e; color: #4fe7a4; }
    .link { color: #19e5ca; }`
  ]
})
export class PublicTracking {
  private route = inject(ActivatedRoute);
  private service = inject(PublicTrackingService);

  private token = '';

  data = signal<PublicTrackingInfo | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  mapsUrl = computed(() => {
    const d = this.data();
    if (!d || d.lastLatitude == null || d.lastLongitude == null) return null;
    return `https://www.google.com/maps?q=${d.lastLatitude},${d.lastLongitude}`;
  });

  ngOnInit(): void {
    this.token = this.route.snapshot.paramMap.get('token') ?? '';
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.service.getByToken(this.token).subscribe({
      next: (info) => {
        this.data.set(info);
        this.loading.set(false);
      },
      error: (err) => {
        this.data.set(null);
        this.error.set(
          err.status === 404
            ? 'This tracking link is unavailable or expired.'
            : 'Could not load tracking information. Please try again.'
        );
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
      default:           return '';
    }
  }
}
