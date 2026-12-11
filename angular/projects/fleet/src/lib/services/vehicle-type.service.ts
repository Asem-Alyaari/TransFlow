import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import type {
  CreateUpdateVehicleTypeDto,
  GetVehicleTypesInput,
  VehicleTypeDto,
  VehicleTypeLookupDto,
} from '../models/vehicle-type.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleTypeService {
  private readonly restService = inject(RestService);
  apiName = 'Fleet';

  get(id: string) {
    return this.restService.request<void, VehicleTypeDto>(
      {
        method: 'GET',
        url: `/api/fleet/vehicle-types/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetVehicleTypesInput) {
    return this.restService.request<void, PagedResultDto<VehicleTypeDto>>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-types',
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

  create(input: CreateUpdateVehicleTypeDto) {
    return this.restService.request<CreateUpdateVehicleTypeDto, VehicleTypeDto>(
      {
        method: 'POST',
        url: '/api/fleet/vehicle-types',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateVehicleTypeDto) {
    return this.restService.request<CreateUpdateVehicleTypeDto, VehicleTypeDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-types/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, VehicleTypeDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-types/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/fleet/vehicle-types/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, VehicleTypeLookupDto[]>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-types/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
