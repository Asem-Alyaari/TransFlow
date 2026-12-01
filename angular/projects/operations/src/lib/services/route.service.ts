import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  CreateUpdateRouteDto,
  GetRoutesInput,
  RouteCardDto,
  RouteDetailDto,
  RouteLookupDto,
  StationLookupDto,
} from '../models/operations.model';

@Injectable({
  providedIn: 'root',
})
export class RouteService {
  private readonly restService = inject(RestService);
  apiName = 'Operations';

  getList(input: GetRoutesInput) {
    return this.restService.request<void, PagedResultDto<RouteCardDto>>(
      {
        method: 'GET',
        url: '/api/operations/routes',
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

  get(id: string) {
    return this.restService.request<void, RouteDetailDto>(
      {
        method: 'GET',
        url: `/api/operations/routes/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateRouteDto) {
    return this.restService.request<CreateUpdateRouteDto, RouteDetailDto>(
      {
        method: 'POST',
        url: '/api/operations/routes',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateRouteDto) {
    return this.restService.request<CreateUpdateRouteDto, RouteDetailDto>(
      {
        method: 'PUT',
        url: `/api/operations/routes/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, RouteDetailDto>(
      {
        method: 'PUT',
        url: `/api/operations/routes/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, RouteLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/routes/lookup',
      },
      { apiName: this.apiName },
    );
  }

  getStationsLookup() {
    return this.restService.request<void, StationLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/stations/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
