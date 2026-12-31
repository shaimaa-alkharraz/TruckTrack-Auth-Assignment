import { AfterViewInit, Component, ElementRef, OnChanges, OnDestroy, ViewChild, input, output } from '@angular/core';
import * as L from 'leaflet';

@Component({
  selector: 'app-zone-map',
  template: `
    <p class="hint">Click the map to set the center, or enter the coordinates above.</p>
    <div #canvas class="canvas" role="region" aria-label="Zone location map"></div>
  `,
  styles: `
    :host { display: block; margin: 1rem 0; }
    .hint { color: var(--muted); margin-bottom: .4rem; }
    .canvas { height: clamp(250px, 34vh, 390px); border: 1px solid var(--line); border-radius: 10px; isolation: isolate; }
  `,
})
export class ZoneMap implements AfterViewInit, OnChanges, OnDestroy {
  readonly latitude = input.required<number | null>();
  readonly longitude = input.required<number | null>();
  readonly radius = input.required<number | null>();
  readonly disabled = input(false);
  readonly locationPicked = output<{ latitude: number; longitude: number }>();

  @ViewChild('canvas', { static: true }) private canvas!: ElementRef<HTMLDivElement>;
  private map?: L.Map;
  private point?: L.CircleMarker;
  private boundary?: L.Circle;

  ngAfterViewInit(): void {
    this.map = L.map(this.canvas.nativeElement).setView([31.95, 35.93], 9);
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
    }).addTo(this.map);
    this.map.on('click', (event: L.LeafletMouseEvent) => {
      if (this.disabled()) return;
      const { lat, lng } = event.latlng.wrap();
      this.locationPicked.emit({ latitude: Number(lat.toFixed(6)), longitude: Number(lng.toFixed(6)) });
    });
    this.draw(true);
  }

  ngOnChanges(): void { this.draw(false); }

  private draw(initial: boolean): void {
    if (!this.map) return;
    this.point?.remove();
    this.boundary?.remove();
    const lat = this.latitude();
    const lng = this.longitude();
    if (lat === null || lng === null || !Number.isFinite(lat) || !Number.isFinite(lng) || Math.abs(lat) > 90 || Math.abs(lng) > 180) return;
    const position: L.LatLngTuple = [lat, lng];
    const radius = this.radius();
    if (radius !== null && Number.isFinite(radius) && radius > 0) {
      this.boundary = L.circle(position, { radius, color: '#08766e', weight: 2, fillOpacity: .16, interactive: false }).addTo(this.map);
      if (initial) this.map.fitBounds(this.boundary.getBounds(), { padding: [20, 20], maxZoom: 16 });
    } else if (initial) {
      this.map.setView(position, 14);
    }
    this.point = L.circleMarker(position, { radius: 5, color: '#083e44', fillColor: '#23edd1', fillOpacity: 1, interactive: false }).addTo(this.map);
    if (!this.map.getBounds().contains(position)) this.map.panTo(position, { animate: false });
  }

  ngOnDestroy(): void { this.map?.remove(); }
}
