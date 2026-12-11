import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import type {
  CreateUpdateDriverDto,
  DriverDto,
  DriverLookupDto,
  GetDriversInput,
  UpdateDriverStatusDto,
} from '../models/driver.model';

@Injectable({
  providedIn: 'root',
})
export class DriverService {
  private readonly restService = inject(RestService);
  apiName = 'Fleet';

  get(id: string) {
    return this.restService.request<void, DriverDto>(
      {
        method: 'GET',
        url: `/api/fleet/drivers/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetDriversInput) {
    return this.restService.request<void, PagedResultDto<DriverDto>>(
      {
        method: 'GET',
        url: '/api/fleet/drivers',
        params: {
          filter: input.filter,
          status: input.status,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateDriverDto) {
    return this.restService.request<CreateUpdateDriverDto, DriverDto>(
      {
        method: 'POST',
        url: '/api/fleet/drivers',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateDriverDto) {
    return this.restService.request<CreateUpdateDriverDto, DriverDto>(
      {
        method: 'PUT',
        url: `/api/fleet/drivers/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  updateStatus(id: string, input: UpdateDriverStatusDto) {
    return this.restService.request<UpdateDriverStatusDto, DriverDto>(
      {
        method: 'PUT',
        url: `/api/fleet/drivers/${id}/status`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/fleet/drivers/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup(filter?: string) {
    return this.restService.request<void, DriverLookupDto[]>(
      {
        method: 'GET',
        url: '/api/fleet/drivers/lookup',
        params: {
          filter: filter || undefined,
        },
      },
      { apiName: this.apiName },
    );
  }
}
