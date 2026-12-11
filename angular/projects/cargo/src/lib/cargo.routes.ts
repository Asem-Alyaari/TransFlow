import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { CargoManifestComponent } from './components/cargo-manifest/cargo-manifest.component';
import { CargoTariffsComponent } from './components/cargo-tariffs/cargo-tariffs.component';
import { NewParcelComponent } from './components/new-parcel/new-parcel.component';
import { ParcelsListComponent } from './components/parcels-list/parcels-list.component';
import { PassengerBaggageComponent } from './components/passenger-baggage/passenger-baggage.component';

export const cargoRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'new',
        component: NewParcelComponent,
        canActivate: [permissionGuard],
        data: { requiredPolicy: 'Cargo.Parcels.Create' },
      },
      {
        path: 'parcels',
        component: ParcelsListComponent,
        canActivate: [permissionGuard],
        data: { requiredPolicy: 'Cargo.Parcels' },
      },
      {
        path: 'manifest',
        component: CargoManifestComponent,
        canActivate: [permissionGuard],
        data: { requiredPolicy: 'Cargo.Manifest' },
      },
      {
        path: 'baggage',
        component: PassengerBaggageComponent,
        canActivate: [permissionGuard],
        data: { requiredPolicy: 'Cargo.Baggage' },
      },
      {
        path: 'tariffs',
        component: CargoTariffsComponent,
        canActivate: [permissionGuard],
        data: { requiredPolicy: 'Cargo.Tariffs' },
      },
    ],
  },
];
