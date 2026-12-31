import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ZoneMap } from './zone-map';
import { BehaviorSubject, Observable, catchError, map, of, startWith, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';

type ZoneType = 'Delivery' | 'Warehouse' | 'Restricted';

interface ZoneDraft {
  name: string;
  type: ZoneType;
  customerId: number | null;
  latitude: number | null;
  longitude: number | null;
  radiusMeters: number | null;
}

interface Zone extends ZoneDraft { id: number; }

interface ZonePage {
  items: Zone[];
  page: number;
  totalPages: number;
  totalCount: number;
}

type View = { kind: 'loading' } | { kind: 'ready'; data: ZonePage } | { kind: 'error'; message: string };

@Component({
  selector: 'app-zones',
  imports: [FormsModule, ZoneMap],
  templateUrl: './zones.html',
  styleUrl: './zones.scss',
})
export class Zones {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly page = new BehaviorSubject(1);
  private readonly baseUrl= environment.apiUrl;
  protected readonly busy = signal(false);
  protected readonly message = signal('');
  protected readonly error = signal('');
  protected draft: ZoneDraft | null = null;
  private editingId: number | null = null;

  protected readonly view = toSignal(this.page.pipe(switchMap(page =>
    this.http.get<ZonePage>(`${this.baseUrl}/zones`, { params: { page, pageSize: 10 } }).pipe(
      map((data): View => ({ kind: 'ready', data })),
      catchError(() => of<View>({ kind: 'error', message: 'Could not load zones. Check the API connection and retry.' })),
      startWith({ kind: 'loading' } as const),
    ),
  )), { requireSync: true });

  protected open(zone?: Zone): void {
    this.editingId = zone?.id ?? null;
    this.error.set('');
    this.message.set('');
    this.draft = zone ? { ...zone } : {
      name: '', type: 'Delivery', customerId: null, latitude: null, longitude: null, radiusMeters: null,
    };
  }

  protected get isEditing(): boolean { return this.editingId !== null; }

  protected close(): void {
    this.draft = null;
    this.editingId = null;
    this.error.set('');
  }

  protected save(draft: ZoneDraft): void {
    if (this.busy()) return;
    const { name, type, customerId, latitude, longitude, radiusMeters } = draft;
    if (!name.trim()) {
      this.error.set('Enter a zone name.');
      return;
    }
    if (radiusMeters === null || radiusMeters <= 0) {
      this.error.set('Enter a radius greater than zero.');
      return;
    }
    const body = { name: name.trim(), type, customerId: type === 'Delivery' ? customerId : null, latitude, longitude, radiusMeters };
    const request = this.isEditing
      ? this.http.put<void>(`${this.baseUrl}/zones/${this.editingId}`, body)
      : this.http.post<Zone>(`${this.baseUrl}/zones`, body);
    this.submit(request, `${this.isEditing ? 'Updated' : 'Added'} ${body.name}.`);
  }

  protected remove(zone: Zone): void {
    if (this.busy() || !window.confirm(`Delete ${zone.name}?`)) return;
    this.submit(this.http.delete<void>(`${this.baseUrl}/zones/${zone.id}`), `Deleted ${zone.name}.`);
  }

  private submit(request: Observable<unknown>, success: string): void {
    this.busy.set(true);
    this.error.set('');
    this.message.set('');
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.busy.set(false);
        this.close();
        this.message.set(success);
        this.load(1);
      },
      error: (e: HttpErrorResponse) => {
        this.busy.set(false);
        const errors: Record<number, string> = {
          400: 'Check the zone details. Delivery zones require an existing customer ID.',
          401: 'Sign in to manage zones.',
          403: 'Your account cannot manage zones.',
          404: 'This zone could not be found.',
          409: 'This zone is in use by trip stops and cannot be deleted.',
        };
        this.error.set(errors[e.status] ?? 'Could not confirm the change. Check the zone list before retrying.');
      },
    });
  }

  protected load(page = this.page.value): void { this.page.next(page); }
}
