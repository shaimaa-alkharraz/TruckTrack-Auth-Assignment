import { Component, computed, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationIcon } from '../../shared/components/navigation-icon';
import { navigationFor, workspaceRole, roleLabels } from '../../shared/navigation';
@Component({selector:'app-workspace-preview', standalone:true, imports:[NavigationIcon], template: `
<div class="pagehead"><div><div class="eyebrow accent">{{ roleName() }} / {{ title() }}</div><h1>{{ roleName() }} {{ title() }}</h1><p>Intelligent fleet operations</p></div><span class="badge gray">Design preview</span></div>
@if (page() === 'dashboard') {
  <section class="metrics">
    @for (metric of metrics(); track metric.label) {
      <article class="panel metric"><div class="metriclabel"><span class="accent"><app-navigation-icon [name]="metric.icon" /></span>{{ metric.label }}</div><strong>—</strong><small>Awaiting API integration</small></article>
    }
  </section>
  <div class="dashboardgrid">
    <section class="panel"><div class="panelhead"><h2><app-navigation-icon name="map" /> {{ role() === 'driver' ? 'Trip overview' : 'Live Operations Map' }}</h2><span class="badge gray">Preview</span></div><div class="map preview-map"><svg class="mapbg" viewBox="0 0 600 320" preserveAspectRatio="xMidYMid slice" aria-hidden="true"><g stroke="#234252" stroke-width="2" fill="none"><path d="M0 40L150 100 220 0M0 200L180 160 340 220 600 140M90 0L150 100 190 320M300 0L340 220 510 320M0 260L180 160 400 80 600 120M450 0L400 80 500 200 600 220M0 120L150 100 400 80 600 20"/></g><path class="routepath" d="M45 260L180 160 250 190 340 220 400 80 550 40" fill="none" stroke="#19e5ca" stroke-width="4" stroke-linecap="round"/><circle class="zonepulse" cx="470" cy="235" r="38" stroke="#ff6a79" stroke-dasharray="5 4" fill="#ff6a7920"/></svg><div class="mapcaption">Illustrative map · not live</div></div></section>
    <section class="panel"><div class="panelhead"><h2><app-navigation-icon name="warn" /> Alerts</h2></div><div class="empty">This panel will display alerts from the API.</div></section>
  </div>
} @else {
  <section class="panel pad"><h2>{{ title() }}</h2><p class="muted" style="margin-top:8px">Page reserved for its assigned team member. Replace this preview with the feature component when ready.</p></section>
}
`, styles:[':host {display:block;} .preview-map {height:320px;}']})
export class WorkspacePreview {
  private readonly route = inject(ActivatedRoute);
  private readonly parent = this.route.parent!;
  private readonly roleParams = toSignal(this.parent.paramMap, {initialValue:this.parent.snapshot.paramMap});
  private readonly pageParams = toSignal(this.route.paramMap, {initialValue:this.route.snapshot.paramMap});
  readonly role = computed(() => workspaceRole(this.roleParams().get('role')));
  readonly roleName = computed(() => roleLabels[this.role()]);
  readonly page = computed(() => this.pageParams().get('page') ?? 'dashboard');
  readonly title = computed(() => navigationFor(this.role()).find(item => item.path === this.page())?.label ?? 'Page unavailable');
  readonly metrics = computed(() => this.role() === 'driver' ? [{label:'Trips this month',icon:'route'},{label:'On-time rate',icon:'clock'},{label:'My alerts',icon:'warn'}] : [{label:'Trucks on road',icon:'truck'},{label:'Trips today',icon:'route'},{label:'On-time rate',icon:'clock'},{label:'Open alerts',icon:'warn'}]);
}
