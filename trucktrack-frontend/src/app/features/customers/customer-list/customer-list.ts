import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { BehaviorSubject, catchError, map, Observable, of, startWith, switchMap } from 'rxjs';
import { environment } from '../../../../environments/environment';

export interface Customer {
  id: number;
  name: string;
  email: string;
  phone: string;
  isActive: boolean;
}

interface CustomerPage {
  items: Customer[];
  totalCount: number;
  page: number;
  totalPages: number;
}

interface ListQuery {
  search: string;
  status: string;
  sortDir: string;
  page: number;
}

type ListState =
  | { kind: 'loading' }
  | { kind: 'ready'; data: CustomerPage }
  | { kind: 'error'; message: string };

@Component({
  selector: 'app-customer-list',
  imports: [RouterLink],
  styleUrl: './customer-list.scss',
  templateUrl: './customer-list.html',
})
export class CustomerList {
  private readonly http = inject(HttpClient);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly formOpen = signal(false);
  protected readonly editing = signal<Customer | null>(null);
  protected readonly saving = signal(false);
  protected readonly saveError = signal('');
  protected readonly notice = signal('');
  private readonly query = new BehaviorSubject<ListQuery>({
    search: '', status: '', sortDir: 'asc', page: 1,
  });

  protected readonly state = toSignal(this.query.pipe(
    switchMap(({ search, status, sortDir, page }) => {
      const params: Record<string, string | number> = { page, pageSize: 10, sortBy: 'name', sortDir };
      if (search) params['search'] = search;
      if (status) params['isActive'] = status;

      return this.http.get<CustomerPage>(`${environment.apiUrl}/customers`, { params }).pipe(
        map((data): ListState => ({ kind: 'ready', data })),
        catchError((error: HttpErrorResponse) => {
          let message = 'Could not load customers. Check the API connection and try again.';
          if (error.status === 401) message = 'Sign in to view customers.';
          if (error.status === 403) message = 'Your account does not have access to customers.';
          return of<ListState>({ kind: 'error', message });
        }),
        startWith({ kind: 'loading' } as const),
      );
    }),
  ), { requireSync: true });

  protected apply(search: string, status: string, sortDir: string): void {
    this.query.next({ search: search.trim(), status, sortDir, page: 1 });
  }

  protected goTo(page: number): void {
    this.query.next({ ...this.query.value, page });
  }

  protected retry(): void {
    this.query.next(this.query.value);
  }

  protected openForm(customer: Customer | null = null): void {
    this.editing.set(customer);
    this.notice.set('');
    this.saveError.set('');
    this.formOpen.set(true);
  }

  protected save(name: string, phone: string, email: string): void {
    if (this.saving()) return;
    const customer = { name: name.trim(), phone: phone.trim(), email: email.trim() };
    if (!customer.name) {
      this.saveError.set('Enter a customer name.');
      return;
    }
    const editing = this.editing();
    const request = editing
      ? this.http.put<Customer>(`${environment.apiUrl}/customers/${editing.id}`, customer)
      : this.http.post<Customer>(`${environment.apiUrl}/customers`, customer);
    this.submitChange(request.pipe(map(saved => `${editing ? 'Updated' : 'Added'} ${saved.name}.`)));
  }

  protected toggleActive(customer: Customer): void {
    if (this.saving() || this.formOpen()) return;
    const isActive = !customer.isActive;
    const request = this.http.put<Customer>(`${environment.apiUrl}/customers/${customer.id}/active`, { isActive });
    this.submitChange(request.pipe(map(saved => `${isActive ? 'Activated' : 'Deactivated'} ${saved.name}.`)));
  }

  protected remove(customer: Customer): void {
    if (this.saving() || this.formOpen()) return;
    if (!window.confirm(`Delete ${customer.name}? This marks the customer inactive.`)) return;
    const request = this.http.delete<void>(`${environment.apiUrl}/customers/${customer.id}`).pipe(
      map(() => `${customer.name} is now inactive.`),
    );
    this.submitChange(request, 'This customer has trips. Use Deactivate instead.');
  }

  private submitChange(request: Observable<string>, conflict = 'A customer with these details already exists.'): void {
    this.saveError.set('');
    this.notice.set('');
    this.saving.set(true);
    request
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (message) => {
          this.saving.set(false);
          this.formOpen.set(false);
          this.notice.set(message);
          this.goTo(1);
        },
        error: (error: HttpErrorResponse) => {
          this.saving.set(false);
          const messages: Record<number, string> = {
            400: 'Check the name, phone and email, then try again.',
            401: 'Sign in to save customer changes.',
            403: 'Your account cannot make this change.',
            404: 'This customer could not be found. Refresh the list.',
            409: conflict,
          };
          this.saveError.set(messages[error.status] ?? 'Could not confirm the save. Check the customer list before retrying.');
        },
      });
  }
}
