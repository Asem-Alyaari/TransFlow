import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  BulkGenerateTripsDto,
  CreateTripDto,
  FleetDriverLookupDto,
  FleetVehicleLookupDto,
  GetTripsInput,
  TripDto,
} from '../models/operations.model';

@Injectable({
  providedIn: 'root',
})
export class TripService {
  private readonly restService = inject(RestService);
  apiName = 'Operations';

  getList(input: GetTripsInput) {
    return this.restService.request<void, PagedResultDto<TripDto>>(
      {
        method: 'GET',
        url: '/api/operations/trips',
        params: {
          tripDate: input.tripDate,
          routeId: input.routeId,
          status: input.status,
          filter: input.filter,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  get(id: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'GET',
        url: `/api/operations/trips/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateTripDto) {
    return this.restService.request<CreateTripDto, TripDto>(
      {
        method: 'POST',
        url: '/api/operations/trips',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  bulkGenerate(input: BulkGenerateTripsDto) {
    return this.restService.request<BulkGenerateTripsDto, TripDto[]>(
      {
        method: 'POST',
        url: '/api/operations/trips/bulk-generate',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  start(id: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'POST',
        url: `/api/operations/trips/${id}/start`,
      },
      { apiName: this.apiName },
    );
  }

  complete(id: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'POST',
        url: `/api/operations/trips/${id}/complete`,
      },
      { apiName: this.apiName },
    );
  }

  cancel(id: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'POST',
        url: `/api/operations/trips/${id}/cancel`,
      },
      { apiName: this.apiName },
    );
  }

  assignDriver(tripId: string, driverId: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'PUT',
        url: `/api/operations/trips/${tripId}/assign-driver/${driverId}`,
      },
      { apiName: this.apiName },
    );
  }

  assignVehicle(tripId: string, vehicleId: string) {
    return this.restService.request<void, TripDto>(
      {
        method: 'PUT',
        url: `/api/operations/trips/${tripId}/assign-vehicle/${vehicleId}`,
      },
      { apiName: this.apiName },
    );
  }

  getActiveVehiclesLookup() {
    return this.restService.request<void, FleetVehicleLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/trips/vehicles-lookup',
      },
      { apiName: this.apiName },
    );
  }

  getActiveDriversLookup() {
    return this.restService.request<void, FleetDriverLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/trips/drivers-lookup',
      },
      { apiName: this.apiName },
    );
  }
}
