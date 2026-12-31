import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BehaviorSubject, Observable, catchError, map, of, startWith, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';

type Status = 'Available' | 'OnTrip' | 'Maintenance';
export interface Truck {
  id: number;
  plateNumber: string;
  model: string;
  capacityTons: number;
  status: Status;
  photoUrl: string | null;
}
interface Draft {
  plateNumber: string;
  model: string;
  capacityTons: number | null;
  status: Status;
}
interface TruckPage { items: Truck[]; page: number; totalPages: number; totalCount: number; }
type View = { kind: 'loading' } | { kind: 'ready'; data: TruckPage } | { kind: 'error'; message: string };

@Component({
  selector: 'app-trucks',
  imports: [FormsModule, RouterLink],
  templateUrl: './trucks.html',
  styleUrl: './trucks.scss',
})
export class Trucks {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  private readonly query = new BehaviorSubject({ search: '', status: '', sortBy: 'plateNumber', sortDir: 'asc', page: 1 });
  private readonly baseUrl = environment.apiUrl;
  protected readonly busy = signal(false);
  protected readonly notice = signal('');
  protected readonly error = signal('');
  protected editing: Truck | null = null;
  protected draft: Draft | null = null;

  protected readonly view = toSignal(this.query.pipe(switchMap(({search, status, sortBy, sortDir, page}) => {
    const params: Record<string, string | number> = { page, pageSize: 10, sortBy, sortDir };
    if (search) params['search'] = search;
    if (status) params['status'] = status;
    return this.http.get<TruckPage>(`${this.baseUrl}/trucks`, { params }).pipe(
      map((data): View => ({ kind: 'ready', data })),
      catchError((e: HttpErrorResponse) => of<View>({ kind: 'error', message: this.errorText(e, 'Could not load the fleet. Check the API connection.') })),
      startWith({ kind: 'loading' } as const),
    );
  })), { requireSync: true });

  protected filter(search: string, status: string, sortBy: string, sortDir: string): void {
    this.query.next({ search: search.trim(), status, sortBy, sortDir, page: 1 });
  }
  protected load(page = this.query.value.page): void { this.query.next({ ...this.query.value, page }); }

  protected open(truck: Truck | null = null): void {
    this.error.set('');
    this.notice.set('');
    this.editing = truck;
    this.draft = truck ? { ...truck } : { plateNumber: '', model: '', capacityTons: null, status: 'Available' };
  }
  protected close(): void {
    this.draft = null;
    this.editing = null;
    this.error.set('');
  }

  protected save(draft: Draft): void {
    if (this.busy()) return;
    const body = { plateNumber: draft.plateNumber.trim(), model: draft.model.trim(), capacityTons: draft.capacityTons };
    if (!body.plateNumber || !body.model) {
      this.error.set('Enter a plate number and model.');
      return;
    }
    const request = this.editing
      ? this.http.put<Truck>(`${this.baseUrl}/trucks/${this.editing.id}`, { ...body, status: draft.status })
      : this.http.post<Truck>(`${this.baseUrl}/trucks`, body);
    this.change(request, `Saved ${body.plateNumber}.`, 'This plate number already exists or the truck is on a trip.');
  }

  protected remove(truck: Truck): void {
    if (this.busy() || !window.confirm(`Delete truck ${truck.plateNumber}?`)) return;
    this.change(this.http.delete<void>(`${this.baseUrl}/trucks/${truck.id}`), `Deleted ${truck.plateNumber}.`, 'A truck with trip records cannot be deleted.');
  }

  protected upload(truck: Truck, input: HTMLInputElement): void {
    const file = input.files?.[0];
    input.value = '';
    if (!file || this.busy()) return;
    if (!/\.(jpe?g|png|webp)$/i.test(file.name) || !file.size || file.size > 5 * 1024 * 1024) {
      this.error.set('Choose a JPG, PNG or WebP image up to 5 MB.');
      return;
    }
    const data = new FormData();
    data.append('file', file);
    this.change(this.http.post(`${this.baseUrl}/trucks/${truck.id}/photo`, data), `Photo updated for ${truck.plateNumber}.`, 'The photo could not be updated.');
  }

  private change(request: Observable<unknown>, success: string, conflict: string): void {
    this.busy.set(true);
    this.error.set('');
    this.notice.set('');
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.close();
        this.busy.set(false);
        this.notice.set(success);
        this.load(1);
      },
      error: (e: HttpErrorResponse) => {
        this.busy.set(false);
        this.error.set(e.status === 409 ? conflict : this.errorText(e, 'Could not confirm the change. Check the fleet before retrying.'));
      },
    });
  }
  private errorText(e: HttpErrorResponse, fallback: string): string {
    const messages: Record<number, string> = {
      400: 'Check the truck details or image format.',
      401: 'Sign in to access the fleet.',
      403: 'Your account cannot manage the fleet.',
      404: 'The truck could not be found.',
    };
    return messages[e.status] ?? fallback;
  }
}
