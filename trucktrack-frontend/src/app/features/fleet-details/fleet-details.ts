import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subject, catchError, combineLatest, map, of, startWith, switchMap } from 'rxjs';
import type { Customer } from '../customers/customer-list/customer-list';
import type { Truck } from '../trucks/trucks';
import { environment } from '../../../environments/environment';

type Details =
  | { kind: 'customer'; data: Customer }
  | { kind: 'truck'; data: Truck }
  | { kind: 'error'; message: string }
  | { kind: 'loading' };

@Component({
  selector: 'app-fleet-details',
  imports: [RouterLink],
  templateUrl: './fleet-details.html',
  styles: `
    :host { display: block; }
    article { padding: 1rem; }
    dl { display: grid; grid-template-columns: max-content minmax(0, 1fr); gap: .6rem 1.5rem; }
    dt { color: var(--muted); }
    dd { margin: 0; overflow-wrap: anywhere; }
    img { width: min(100%, 26rem); height: auto; border-radius: .5rem; }
  `,
})
export class FleetDetails {
  private readonly route = inject(ActivatedRoute);
  private readonly http = inject(HttpClient);
  protected readonly isCustomer = this.route.snapshot.data['resource'] === 'customers';
  protected readonly reload = new Subject<void>();

  protected readonly view = toSignal(combineLatest([
    this.route.paramMap, this.reload.pipe(startWith(undefined)),
  ]).pipe(switchMap(([params]) => {
    const id = params.get('id') ?? '';
    if (!/^[1-9]\d*$/.test(id) || Number(id) > 2147483647) {
      return of<Details>({ kind: 'error', message: 'Invalid record ID.' });
    }
    const missing: Details = { kind: 'error', message: 'Record not found.' };
    const request = this.isCustomer
      ? this.http.get<Customer | null>(`${environment.apiUrl}/customers/${id}`).pipe(map((data): Details => data ? { kind: 'customer', data } : missing))
      : this.http.get<Truck | null>(`${environment.apiUrl}/trucks/${id}`).pipe(map((data): Details => data ? { kind: 'truck', data } : missing));
    return request.pipe(
      startWith({ kind: 'loading' } as const),
      catchError((e: HttpErrorResponse) => {
        const messages: Record<number, string> = {
          401: 'Sign in to view details.', 403: 'Your account cannot view this record.', 404: 'Record not found.',
        };
        return of<Details>({ kind: 'error', message: messages[e.status] ?? 'Could not load details. Check the API connection.' });
      }),
    );
  })), { requireSync: true });
}
