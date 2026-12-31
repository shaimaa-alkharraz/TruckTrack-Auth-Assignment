import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormArray, FormControl, NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { TripsApiService, tripsError } from '../../trips-api.service';
import { CustomerOption, ZoneOption } from '../../trip.models';

@Component({
  selector: 'app-trip-create', standalone: true, imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './trip-create.html', styleUrl: './trip-create.scss'
})
export class TripCreatePage {
  private readonly api = inject(TripsApiService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  readonly customers = signal<CustomerOption[]>([]);
  readonly zones = signal<ZoneOption[]>([]);
  readonly loadingOptions = signal(true);
  readonly saving = signal(false);
  readonly error = signal('');
  readonly form = this.fb.group({
    customerId: new FormControl<number | null>(null, Validators.required),
    reference: this.fb.control('', [Validators.required, Validators.maxLength(30)]),
    plannedStart: this.fb.control('', Validators.required),
    expectedArrival: this.fb.control('', Validators.required),
    stops: this.fb.array<FormControl<number>>([this.fb.control(0, Validators.min(1))])
  });
  get stopControls(): FormArray<FormControl<number>> { return this.form.controls.stops; }
  get customerId(): number | null { return this.form.controls.customerId.value; }
  allowedZones(): ZoneOption[] {
    return this.zones().filter(zone => zone.type !== 'Restricted' &&
      (zone.type === 'Warehouse' || zone.customerId === this.customerId));
  }
  zoneAt(index: number): ZoneOption | undefined {
    return this.zones().find(zone => zone.id === Number(this.stopControls.at(index).value));
  }
  hasDeliveryStop(): boolean { return this.stopControls.controls.some(control => this.zoneAt(this.stopControls.controls.indexOf(control))?.type === 'Delivery'); }
  hasDuplicateStops(): boolean {
    const ids = this.stopControls.controls.map(control => control.value).filter(id => id > 0);
    return new Set(ids).size !== ids.length;
  }
  constructor() {
    const sub = forkJoin({ customers: this.api.customers(), zones: this.api.zones() }).subscribe({
      next: value => { this.customers.set(value.customers.filter(c => c.isActive)); this.zones.set(value.zones); this.loadingOptions.set(false); },
      error: err => { this.error.set(tripsError(err)); this.loadingOptions.set(false); }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
  addStop(): void { this.stopControls.push(this.fb.control(0, Validators.min(1))); }
  removeStop(index: number): void { if (this.stopControls.length > 1) this.stopControls.removeAt(index); }
  moveStop(index: number, direction: -1 | 1): void {
    const target = index + direction;
    if (target < 0 || target >= this.stopControls.length) return;
    const control = this.stopControls.at(index);
    this.stopControls.removeAt(index);
    this.stopControls.insert(target, control);
  }
  submit(): void {
    this.error.set('');
    this.form.markAllAsTouched();
    const planned = Date.parse(this.form.controls.plannedStart.value);
    const arrival = Date.parse(this.form.controls.expectedArrival.value);
    if (this.form.invalid || !Number.isFinite(planned) || !Number.isFinite(arrival) || arrival <= planned ||
        this.stopControls.length === 0 || this.hasDuplicateStops() || !this.hasDeliveryStop()) {
      this.error.set('Select an active customer and valid stops. Include a Delivery stop, avoid duplicate zones, and set arrival after planned start.');
      return;
    }
    const customer = this.customers().find(item => item.id === this.customerId);
    if (!customer) { this.error.set('Select an active customer.'); return; }
    this.saving.set(true);
    const body = {
      customerId: customer.id, customerName: customer.name, customerPhone: customer.phone, customerEmail: customer.email,
      reference: this.form.controls.reference.value.trim(),
      plannedStart: new Date(planned).toISOString(), expectedArrival: new Date(arrival).toISOString(),
      stops: this.stopControls.controls.map(control => ({ zoneId: control.value }))
    };
    const sub = this.api.create(body).subscribe({
      next: trip => { this.saving.set(false); void this.router.navigate(['../', trip.id], { relativeTo: this.route }); },
      error: err => { this.error.set(tripsError(err)); this.saving.set(false); }
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
}
