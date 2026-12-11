import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import type { DriverLookupDto } from '../models/driver.model';
import type {
  CreateUpdateVehicleDto,
  GetVehiclesInput,
  UpdateVehicleStatusDto,
  VehicleDto,
} from '../models/vehicle.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleService {
  private readonly restService = inject(RestService);
  apiName = 'Fleet';

  get(id: string) {
    return this.restService.request<void, VehicleDto>(
      {
        method: 'GET',
        url: `/api/fleet/vehicles/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetVehiclesInput) {
    return this.restService.request<void, PagedResultDto<VehicleDto>>(
      {
        method: 'GET',
        url: '/api/fleet/vehicles',
        params: {
          filter: input.filter,
          status: input.status,
          type: input.type,
          vehicleGroupId: input.vehicleGroupId,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateVehicleDto) {
    return this.restService.request<CreateUpdateVehicleDto, VehicleDto>(
      {
        method: 'POST',
        url: '/api/fleet/vehicles',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateVehicleDto) {
    return this.restService.request<CreateUpdateVehicleDto, VehicleDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicles/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  updateStatus(id: string, input: UpdateVehicleStatusDto) {
    return this.restService.request<UpdateVehicleStatusDto, VehicleDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicles/${id}/status`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/fleet/vehicles/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  searchDriversLookup(filter?: string) {
    return this.restService.request<void, DriverLookupDto[]>(
      {
        method: 'GET',
        url: '/api/fleet/vehicles/drivers-lookup',
        params: {
          filter: filter || undefined,
        },
      },
      { apiName: this.apiName },
    );
  }
}
