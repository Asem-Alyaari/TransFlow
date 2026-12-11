import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import type {
  CreateUpdateVehicleServiceDto,
  GetVehicleServicesInput,
  VehicleServiceDto,
  VehicleServiceLookupDto,
} from '../models/vehicle-service.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleServiceService {
  private readonly restService = inject(RestService);
  apiName = 'Fleet';

  get(id: string) {
    return this.restService.request<void, VehicleServiceDto>(
      {
        method: 'GET',
        url: `/api/fleet/vehicle-services/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetVehicleServicesInput) {
    return this.restService.request<void, PagedResultDto<VehicleServiceDto>>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-services',
        params: {
          filter: input.filter,
          isActive: input.isActive,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateVehicleServiceDto) {
    return this.restService.request<CreateUpdateVehicleServiceDto, VehicleServiceDto>(
      {
        method: 'POST',
        url: '/api/fleet/vehicle-services',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateVehicleServiceDto) {
    return this.restService.request<CreateUpdateVehicleServiceDto, VehicleServiceDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-services/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, VehicleServiceDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-services/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/fleet/vehicle-services/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, VehicleServiceLookupDto[]>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-services/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
