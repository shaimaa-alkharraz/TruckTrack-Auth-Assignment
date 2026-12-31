import { Routes } from '@angular/router';

export const DRIVER_ROUTES: Routes = [
  {
    path: 'trips',
    loadComponent: () =>
      import(`./component/driver-trips/driver-trips`)
        .then((m) => m.DriverTrips),
  },
];