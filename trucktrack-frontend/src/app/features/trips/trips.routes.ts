import { Routes } from '@angular/router';
import { TripListPage } from './pages/trip-list/trip-list';
import { TripCreatePage } from './pages/trip-create/trip-create';
import { TripDetailsPage } from './pages/trip-details/trip-details';

export const TRIPS_ROUTES: Routes = [
  { path: '', component: TripListPage },
  { path: 'new', component: TripCreatePage },
  { path: ':id', component: TripDetailsPage }
];
