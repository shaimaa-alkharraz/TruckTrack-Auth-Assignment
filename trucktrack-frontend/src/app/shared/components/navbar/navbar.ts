import { Component, computed, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NavigationIcon } from '../navigation-icon';
import { roleLabels, WorkspaceRole } from '../../navigation';
import { AuthService } from '../../../core/auth/auth.service';
import { timer } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NotificationsService } from '../../../features/notifications/services/notifications.service';
@Component({selector:'app-navbar', standalone:true, imports:[RouterLink, NavigationIcon], templateUrl:'./navbar.html', styleUrl:'./navbar.scss'})
export class Navbar {
  private readonly notifications = inject(NotificationsService);

  readonly auth = inject(AuthService);
  readonly role = input.required<WorkspaceRole>();
  readonly menuOpen = input(false);
  readonly toggleMenu = output<void>();
  readonly label = computed(() => roleLabels[this.role()]);
  readonly name = computed(() => this.auth.session()?.user.fullName || this.label());
  readonly initials = computed(() => this.name().split(/\s+/).filter(Boolean).slice(0,2).map(p => p[0].toUpperCase()).join(''));

  readonly unread = this.notifications.unreadCount;
  readonly unreadLabel = computed(() => (this.unread() > 99 ? '99+' : String(this.unread())));

  constructor() {
    // refresh now, then every 30 seconds (SignalR can replace this later)
    timer(0, 30_000)
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.notifications.refreshUnReadCount());
  }
}
