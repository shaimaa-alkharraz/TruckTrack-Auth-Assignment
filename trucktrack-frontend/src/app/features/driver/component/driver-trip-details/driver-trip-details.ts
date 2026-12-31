import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DriverService } from '../../services/driver.service';
import { TripDetails, TripStop } from '../../models/TripStop';
import { TripStatus } from '../../models/trip.model';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { environment } from '../../../../../environments/environment';


@Component({
  selector: 'app-driver-trip-details',
  imports: [DatePipe, RouterLink, ReactiveFormsModule],
  templateUrl: './driver-trip-details.html',
  styles: [`
    .info { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 16px; padding: 0 18px 18px; }
    .info small { display: block; margin-bottom: 4px; }
    .actionbar { display: flex; align-items: center; gap: 12px; padding: 0 18px 16px; }
    .err { color: #ff6a79; }

    .podform { display: grid; gap: 12px; padding: 0 18px 18px; max-width: 420px; }
    .podform label { display: grid; gap: 6px; }
    .podform input[type='text'] {
      font: inherit; color: inherit; background: #142537;
      border: 1px solid #22384a; border-radius: 9px; padding: 10px 12px;
    }
    .podform button[type='submit'] { justify-self: start; }
    .pod-thumb {
  display: block;
  width: 64px;
  height: 44px;
  object-fit: cover;
  border-radius: 8px;
  border: 1px solid #22384a;
}
  `],
})
export class DriverTripDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private driverService = inject(DriverService);
  private fb = inject(FormBuilder);
  private readonly apiOrigin = environment.apiUrl.replace(/\/api\/?$/, '');

  trip = signal<TripDetails | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);
 starting = signal(false);
  actionError = signal<string | null>(null);

  private tripId = 0;

  ngOnInit(): void {
    this.tripId = Number(this.route.snapshot.paramMap.get('id'));

    if (!this.tripId) {
      this.error.set('Invalid trip id.');
      this.loading.set(false);
      return;
    }

    this.load();
  }


  load(): void {
    this.driverService.getTripById(this.tripId).subscribe({
      next: (trip) => {
        this.trip.set(trip);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.status === 404 ? 'Trip not found.' : 'Could not load trip details.');
        this.loading.set(false);
      },
    });
  }

  startTrip(): void {
    this.starting.set(true);
    this.actionError.set(null);

    this.driverService.startTrip(this.tripId).subscribe({
      next: () => {
        this.starting.set(false);
        this.load();   // reload to show the new status and startedAt
      },
      error: (err) => {
        this.starting.set(false);
        this.actionError.set(
          err.error?.detail ?? err.error?.message ?? 'Could not start the trip.'
        );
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

  selectedStop = signal<TripStop | null>(null);
photo = signal<File | null>(null);
photoError = signal<string | null>(null);
submitting = signal(false);
podError = signal<string | null>(null);

podForm = this.fb.nonNullable.group({
  receiverName: ['', [Validators.required, Validators.minLength(2)]],
});

openPod(stop: TripStop): void {
  this.selectedStop.set(stop);
  this.podForm.reset();
  this.photo.set(null);
  this.photoError.set(null);
  this.podError.set(null);
}

closePod(): void {
  this.selectedStop.set(null);
}

onFileSelected(event: Event): void {
  const input = event.target as HTMLInputElement;
  const file = input.files?.[0] ?? null;

  this.photo.set(null);
  this.photoError.set(null);
  if (!file) return;

  if (!file.type.startsWith('image/')) {
    this.photoError.set('Please choose an image file.');
    return;
  }
  if (file.size > 5 * 1024 * 1024) {
    this.photoError.set('Image must be smaller than 5 MB.');
    return;
  }
  this.photo.set(file);
}

submitPod(): void {
  const stop = this.selectedStop();
  const photo = this.photo();
  if (!stop) return;

  if (this.podForm.invalid) {
    this.podForm.markAllAsTouched();
    return;
  }
  if (!photo) {
    this.photoError.set('A photo is required.');
    return;
  }

  this.submitting.set(true);
  this.podError.set(null);

  this.driverService
    .submitPod(this.tripId, stop.zoneId, this.podForm.controls.receiverName.value, photo)
    .subscribe({
      next: () => {
        this.submitting.set(false);
        this.closePod();
        this.load();   // reload to show the recorded proof
      },
      error: (err) => {
        this.submitting.set(false);
        this.podError.set(
          err.error?.detail ?? err.error?.message ?? 'Could not submit proof of delivery.'
        );
      },
    });
}
photoUrl(path: string): string {
  return path.startsWith('http') ? path : `${this.apiOrigin}${path}`;
}
}