import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  ManifestPassengerDto,
  ManifestTripLookupDto,
  TripManifestDto,
} from '../models/operations.model';

@Injectable({
  providedIn: 'root',
})
export class ManifestService {
  private readonly restService = inject(RestService);
  apiName = 'Operations';

  getTripsLookup(filter?: string) {
    return this.restService.request<void, ManifestTripLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/manifest/trips-lookup',
        params: filter ? { filter } : undefined,
      },
      { apiName: this.apiName },
    );
  }

  getByTrip(tripId: string) {
    return this.restService.request<void, TripManifestDto>(
      {
        method: 'GET',
        url: `/api/operations/manifest/by-trip/${tripId}`,
      },
      { apiName: this.apiName },
    );
  }

  toggleCheckIn(manifestPassengerId: string) {
    return this.restService.request<void, ManifestPassengerDto>(
      {
        method: 'POST',
        url: `/api/operations/manifest/${manifestPassengerId}/toggle-checkin`,
      },
      { apiName: this.apiName },
    );
  }

  checkInAll(tripId: string) {
    return this.restService.request<void, TripManifestDto>(
      {
        method: 'POST',
        url: `/api/operations/manifest/${tripId}/checkin-all`,
      },
      { apiName: this.apiName },
    );
  }
}
