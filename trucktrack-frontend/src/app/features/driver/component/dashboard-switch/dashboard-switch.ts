import { Component, computed, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { DriverDashboard } from '../driver-dashboard/driver-dashboard';
import { WorkspacePreview } from '../../../workspace-preview/workspace-preview';

@Component({
  selector: 'app-dashboard-switch',
  imports: [DriverDashboard, WorkspacePreview],
  template: `
    @if (isDriver()) {
      <app-driver-dashboard />
    } @else {
      <app-workspace-preview />
    }
  `,
})
export class DashboardSwitch {
  private parent = inject(ActivatedRoute).parent!;
  private params = toSignal(this.parent.paramMap, { initialValue: this.parent.snapshot.paramMap });

  isDriver = computed(() => this.params().get('role') === 'driver');
}