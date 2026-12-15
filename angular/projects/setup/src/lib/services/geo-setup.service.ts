import { Injectable, inject } from '@angular/core';
import { ListResultDto, PagedResultDto, RestService } from '@abp/ng.core';
import {
  CityCatalogDto,
  CityDto,
  CityLookupDto,
  CountryCatalogDto,
  CountryDto,
  CountryLookupDto,
  GetCitiesInput,
  GetCountriesInput,
  UpsertCityDto,
  UpsertCountryDto,
} from '../models/setup.model';

@Injectable({
  providedIn: 'root',
})
export class GeoSetupService {
  private readonly restService = inject(RestService);
  apiName = 'TransFlow';

  getCountries(input: GetCountriesInput) {
    return this.restService.request<void, PagedResultDto<CountryDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/countries',
        params: {
          filter: input.filter,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  saveCountriesBatch(items: UpsertCountryDto[]) {
    return this.restService.request<UpsertCountryDto[], void>(
      {
        method: 'POST',
        url: '/api/transflow/setup/geo/countries/batch',
        body: items,
      },
      { apiName: this.apiName },
    );
  }

  deleteCountry(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/transflow/setup/geo/countries/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getStandardCountriesCatalog() {
    return this.restService.request<void, CountryCatalogDto[]>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/countries/catalog',
      },
      { apiName: this.apiName },
    );
  }

  getCountriesLookup() {
    return this.restService.request<void, ListResultDto<CountryLookupDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/countries/lookup',
      },
      { apiName: this.apiName },
    );
  }

  getCities(input: GetCitiesInput) {
    return this.restService.request<void, PagedResultDto<CityDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/cities',
        params: {
          countryId: input.countryId,
          filter: input.filter,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  saveCitiesBatch(items: UpsertCityDto[]) {
    return this.restService.request<UpsertCityDto[], void>(
      {
        method: 'POST',
        url: '/api/transflow/setup/geo/cities/batch',
        body: items,
      },
      { apiName: this.apiName },
    );
  }

  deleteCity(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/transflow/setup/geo/cities/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getStandardCitiesCatalog(countryStandardCode?: string) {
    return this.restService.request<void, CityCatalogDto[]>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/cities/catalog',
        params: { countryStandardCode: countryStandardCode || undefined },
      },
      { apiName: this.apiName },
    );
  }

  getCitiesLookup(countryId?: string) {
    return this.restService.request<void, ListResultDto<CityLookupDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/geo/cities/lookup',
        params: { countryId: countryId || undefined },
      },
      { apiName: this.apiName },
    );
  }
}
