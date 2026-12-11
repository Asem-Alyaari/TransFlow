import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import { OperationsTripLookupDto, TripCargoManifestDto } from '../models/cargo.model';

@Injectable({
  providedIn: 'root',
})
export class CargoManifestService {
  private readonly restService = inject(RestService);
  apiName = 'Cargo';

  getTripsLookup(filter?: string) {
    return this.restService.request<void, OperationsTripLookupDto[]>(
      {
        method: 'GET',
        url: '/api/cargo/manifest/trips-lookup',
        params: filter ? { filter } : undefined,
      },
      { apiName: this.apiName },
    );
  }

  getTripManifest(tripId: string) {
    return this.restService.request<void, TripCargoManifestDto>(
      {
        method: 'GET',
        url: `/api/cargo/manifest/by-trip/${tripId}`,
      },
      { apiName: this.apiName },
    );
  }
}
