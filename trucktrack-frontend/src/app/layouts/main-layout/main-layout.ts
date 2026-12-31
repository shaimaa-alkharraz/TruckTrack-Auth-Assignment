import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { Sidebar } from '../../shared/components/sidebar/sidebar';
import { Navbar } from '../../shared/components/navbar/navbar';
import { NavigationIcon } from '../../shared/components/navigation-icon';
import { navigationFor, workspaceRole } from '../../shared/navigation';
@Component({selector:'app-main-layout', standalone:true,
  imports:[Sidebar, Navbar, NavigationIcon, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl:'./main-layout.html', 
  styleUrl:'./main-layout.scss'})
export class MainLayout {
  private readonly route = inject(ActivatedRoute);
  private readonly params = toSignal(this.route.paramMap, {initialValue: this.route.snapshot.paramMap});
  readonly role = computed(() => workspaceRole(this.params().get('role')));
  readonly menuOpen = signal(false);
  readonly mobileItems = computed(() => {
    const keys = this.role() === 'driver' ? ['dashboard','my-trips','tracking','notifications','profile'] : ['dashboard','live-tracking','trips','alerts','profile'];
    return keys.map(key => navigationFor(this.role()).find(item => item.path === key)!);
  });
}
