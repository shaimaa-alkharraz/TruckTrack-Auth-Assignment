import { CustomerList } from './features/customers/customer-list/customer-list';
import { Zones } from './features/zones/zones';
import { Trucks } from './features/trucks/trucks';
import { FleetDetails } from './features/fleet-details/fleet-details';
import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { ChangePassword } from './features/auth/change-password/change-password';
import { MainLayout } from './layouts/main-layout/main-layout';
import { WorkspacePreview } from './features/workspace-preview/workspace-preview';
import {
  signedInGuard,
  workspaceGuard,
  workspaceChildGuard,
  myAccountGuard
} from './core/auth/auth.guard';
import { adminUsersGuard } from './features/users/users.guard';
import { tripManagerGuard } from './features/trips/trips.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register').then(m => m.Register)
  },
  {
    path: 'forgot-password',
    loadComponent: () =>
      import('./features/auth/forgot-password/forgot-password').then(m => m.ForgotPassword)
  },
  {
    path: 'reset-password',
    loadComponent: () =>
      import('./features/auth/reset-password/reset-password').then(m => m.ResetPassword)
  },
  {
    path: 'my-account',
    canActivate: [myAccountGuard],
    loadComponent: () =>
      import('./features/auth/my-account/my-account').then(m => m.MyAccount)
  },
  { path: 'change-password', component: ChangePassword, canActivate: [signedInGuard] },
  {
    path: 'workspace/:role',
    component: MainLayout,
    canActivate: [workspaceGuard],
    canActivateChild: [workspaceChildGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'users',
        canActivate: [adminUsersGuard],
        loadComponent: () =>
          import('./features/users/users').then(m => m.Users)
      },
      {
        path: 'trips',
        canActivate: [tripManagerGuard],
        loadChildren: () =>
          import('./features/trips/trips.routes').then(m => m.TRIPS_ROUTES)
      },
      {
        path: 'reports',
        canActivate: [tripManagerGuard],
        loadComponent: () =>
          import('./features/trips/pages/trip-reports/trip-reports').then(m => m.TripReportsPage)
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./features/profile/profile').then(m => m.Profile)
      },
      {
        path: 'my-trips',
        loadComponent: () =>
          import('./features/driver/component/driver-trips/driver-trips').then(m => m.DriverTrips)
      },
      {
        path: 'my-trips/:id',
        loadComponent: () =>
          import('./features/driver/component/driver-trip-details/driver-trip-details').then(m => m.DriverTripDetails)
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/driver/component/dashboard-switch/dashboard-switch').then(m => m.DashboardSwitch)
      },
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/notifications/notifications').then(m => m.Notifications)
      },
      {
        path: 'tracking',
        loadComponent: () =>
          import('./features/driver/component/driver-tracking/driver-tracking').then(m => m.DriverTracking)
      },
      { path: 'customers/:id', component: FleetDetails, data: { resource: 'customers' } },
      { path: 'trucks/:id', component: FleetDetails, data: { resource: 'trucks' } },
      { path: 'customers', component: CustomerList },
      { path: 'zones', component: Zones },
      { path: 'trucks', component: Trucks },
      { path: ':page', component: WorkspacePreview }
    ]
  },
  {
    path: 'track/:token',
    loadComponent: () =>
      import('./features/public-tracking/public-tracking/public-tracking').then(m => m.PublicTracking)
  },
  { path: '**', redirectTo: 'login' }
];