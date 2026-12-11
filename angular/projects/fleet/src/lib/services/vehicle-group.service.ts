import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import type {
  CreateUpdateVehicleGroupDto,
  GetVehicleGroupsInput,
  VehicleGroupDto,
  VehicleGroupListDto,
  VehicleGroupLookupDto,
} from '../models/vehicle-group.model';

@Injectable({
  providedIn: 'root',
})
export class VehicleGroupService {
  private readonly restService = inject(RestService);
  apiName = 'Fleet';

  get(id: string) {
    return this.restService.request<void, VehicleGroupDto>(
      {
        method: 'GET',
        url: `/api/fleet/vehicle-groups/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetVehicleGroupsInput) {
    return this.restService.request<void, PagedResultDto<VehicleGroupListDto>>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-groups',
        params: {
          filter: input.filter,
          vehicleTypeId: input.vehicleTypeId,
          isActive: input.isActive,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateVehicleGroupDto) {
    return this.restService.request<CreateUpdateVehicleGroupDto, VehicleGroupDto>(
      {
        method: 'POST',
        url: '/api/fleet/vehicle-groups',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateVehicleGroupDto) {
    return this.restService.request<CreateUpdateVehicleGroupDto, VehicleGroupDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-groups/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, VehicleGroupDto>(
      {
        method: 'PUT',
        url: `/api/fleet/vehicle-groups/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/fleet/vehicle-groups/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, VehicleGroupLookupDto[]>(
      {
        method: 'GET',
        url: '/api/fleet/vehicle-groups/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
