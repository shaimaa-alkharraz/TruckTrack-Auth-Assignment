import { HttpErrorResponse } from '@angular/common/http';
import { Component, signal, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TripsApiService, tripsError } from '../../trips-api.service';

@Component({
  selector: 'app-trip-reports', standalone: true, imports: [FormsModule, RouterLink],
  templateUrl: './trip-reports.html', styleUrl: './trip-reports.scss'
})
export class TripReportsPage {
  private readonly api = inject(TripsApiService);
  readonly from = signal('');
  readonly to = signal('');
  readonly format = signal<'xlsx' | 'pdf'>('xlsx');
  readonly busy = signal(false);
  readonly error = signal('');
  readonly message = signal('');

  async download(): Promise<void> {
    const from = this.from();
    const to = this.to();
    this.error.set(''); this.message.set('');
    const start = Date.parse(`${from}T00:00:00Z`);
    const end = Date.parse(`${to}T00:00:00Z`);
    if (!from || !to || !Number.isFinite(start) || !Number.isFinite(end) || end < start) {
      this.error.set('Choose a valid date range where To is on or after From.'); return;
    }
    if ((end - start) / 86_400_000 > 366) { this.error.set('The report date range cannot exceed one year.'); return; }
    this.busy.set(true);
    try {
      const result = await new Promise<{ blob: Blob; fileName: string }>((resolve, reject) =>
        this.api.exportReport(from, to, this.format()).subscribe({ next: resolve, error: reject }));
      const url = URL.createObjectURL(result.blob);
      const anchor = document.createElement('a');
      anchor.href = url; anchor.download = result.fileName; anchor.click();
      URL.revokeObjectURL(url);
      this.message.set(`Downloaded ${result.fileName}`);
    } catch (err) {
      const response = err instanceof HttpErrorResponse ? err : null;
      if (response?.error instanceof Blob) {
        try {
          const body = JSON.parse(await response.error.text()) as { detail?: string; title?: string };
          this.error.set(body.detail || body.title || tripsError(response));
        } catch { this.error.set(tripsError(response)); }
      } else this.error.set(tripsError(err));
    } finally { this.busy.set(false); }
  }
}
