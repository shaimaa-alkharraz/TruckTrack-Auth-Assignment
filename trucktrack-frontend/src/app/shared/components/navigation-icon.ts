import { Component, input } from '@angular/core';
@Component({selector: 'app-navigation-icon', standalone: true, template: `
<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">
  @switch (name()) {
    @case ('truck') { <path d="M2 5h13v12H2zM15 9h4l3 4v4h-7"/><circle cx="6" cy="18" r="2"/><circle cx="18" cy="18" r="2"/> }
    @case ('home') { <rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/> }
    @case ('map') { <path d="m3 6 6-3 6 3 6-3v15l-6 3-6-3-6 3zM9 3v15M15 6v15"/> }
    @case ('route') { <circle cx="5" cy="5" r="2"/><circle cx="19" cy="19" r="2"/><path d="M5 7v8a4 4 0 0 0 4 4h8M19 17V9a4 4 0 0 0-4-4H7"/> }
    @case ('bell') { <path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/> }
    @case ('users') { <circle cx="9" cy="7" r="3"/><path d="M2 21v-4a4 4 0 0 1 4-4h6a4 4 0 0 1 4 4v4M17 4a3 3 0 0 1 0 6M18 13a4 4 0 0 1 4 4v4"/> }
    @case ('pin') { <path d="M20 10c0 6-8 11-8 11S4 16 4 10a8 8 0 1 1 16 0z"/><circle cx="12" cy="10" r="2.5"/> }
    @case ('chart') { <path d="M3 3v18h18M7 16v-4M12 16V6M17 16v-7"/> }
    @case ('warn') { <path d="M12 3 2 21h20zM12 9v5M12 17h.01"/> }
    @case ('clock') { <circle cx="12" cy="12" r="9"/><path d="M12 6v6l4 2"/> }
    @case ('search') { <circle cx="10" cy="10" r="6"/><path d="m15 15 6 6"/> }
    @case ('plus') { <path d="M12 4v16M4 12h16"/> }
    @case ('check') { <path d="m4 12 5 5L20 6"/> }
    @case ('logout') { <path d="M10 3H4v18h6M10 12h12m-5-5 5 5-5 5"/> }
    @case ('user') { <circle cx="12" cy="7" r="4"/><path d="M4 21v-2a8 8 0 0 1 16 0v2"/> }
    @case ('menu') { <path d="M3 6h18M3 12h18M3 18h18"/> }
    @case ('close') { <path d="m6 6 12 12M18 6 6 18"/> }
    @case ('download') { <path d="M12 3v13m-5-5 5 5 5-5M4 17v4h16v-4"/> }
    @case ('camera') { <rect x="3" y="6" width="18" height="15" rx="2"/><path d="M8 6l2-3h4l2 3"/><circle cx="12" cy="13" r="4"/> }
    @case ('box') { <path d="m12 2 10 5v10l-10 5-10-5V7zM2 7l10 5 10-5M12 12v10"/> }
    @case ('chevron') { <path d="m9 5 7 7-7 7"/> }
    @case ('play') { <path d="m7 3 15 9-15 9z"/> }
    @case ('link') { <path d="M10 13a4 4 0 0 0 6 0l4-4a4 4 0 0 0-6-6l-2 2M14 11a4 4 0 0 0-6 0l-4 4a4 4 0 0 0 6 6l2-2"/> }
    @case ('shield') { <path d="m12 2 9 4v6c0 5-9 10-9 10S3 17 3 12V6z"/><path d="m8 12 3 3 5-6"/> }
    @default { <circle cx="12" cy="12" r="8"/> }
  }
</svg>`, styles: [':host { display: inline-flex; flex-shrink: 0; align-items: center; }']})
export class NavigationIcon { readonly name = input.required<string>(); }
