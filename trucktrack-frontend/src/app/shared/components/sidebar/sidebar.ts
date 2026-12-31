import { Component, computed, inject, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { NavigationIcon } from '../navigation-icon';
import { navigationFor, WorkspaceRole } from '../../navigation';
@Component({ selector:'app-sidebar', standalone:true,
  imports:[RouterLink, RouterLinkActive, NavigationIcon],
  templateUrl:'./sidebar.html', styleUrl:'./sidebar.scss' })
export class Sidebar {
  readonly auth = inject(AuthService);
  readonly role = input.required<WorkspaceRole>();
  readonly open = input(false);
  readonly closeMenu = output<void>();
  readonly items = computed(() => navigationFor(this.role()));
}
