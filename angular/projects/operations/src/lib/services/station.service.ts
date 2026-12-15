import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  CreateUpdateStationDto,
  GetStationsInput,
  StationDto,
  StationLookupDto,
  StationCountryLookupDto,
  StationCityLookupDto,
} from '../models/operations.model';

@Injectable({
  providedIn: 'root',
})
export class StationService {
  private readonly restService = inject(RestService);
  apiName = 'Operations';

  getList(input: GetStationsInput) {
    return this.restService.request<void, PagedResultDto<StationDto>>(
      {
        method: 'GET',
        url: '/api/operations/stations',
        params: {
          filter: input.filter,
          city: input.city,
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
    return this.restService.request<void, StationDto>(
      {
        method: 'GET',
        url: `/api/operations/stations/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateStationDto) {
    return this.restService.request<CreateUpdateStationDto, StationDto>(
      {
        method: 'POST',
        url: '/api/operations/stations',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateStationDto) {
    return this.restService.request<CreateUpdateStationDto, StationDto>(
      {
        method: 'PUT',
        url: `/api/operations/stations/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, StationDto>(
      {
        method: 'PUT',
        url: `/api/operations/stations/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/operations/stations/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, StationLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/stations/lookup',
      },
      { apiName: this.apiName },
    );
  }

  getCountriesLookup() {
    return this.restService.request<void, StationCountryLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/stations/geo/countries',
      },
      { apiName: this.apiName },
    );
  }

  getCitiesLookup(countryId?: string) {
    return this.restService.request<void, StationCityLookupDto[]>(
      {
        method: 'GET',
        url: '/api/operations/stations/geo/cities',
        params: countryId ? { countryId } : undefined,
      },
      { apiName: this.apiName },
    );
  }
}
