import { Injectable, inject } from '@angular/core';
import { ListResultDto, PagedResultDto, RestService } from '@abp/ng.core';
import {
  CurrencyCatalogDto,
  CurrencyDto,
  CurrencyLookupDto,
  GetCurrenciesInput,
  UpsertCurrencyDto,
} from '../models/setup.model';

@Injectable({
  providedIn: 'root',
})
export class CurrencyService {
  private readonly restService = inject(RestService);
  apiName = 'TransFlow';

  getList(input: GetCurrenciesInput) {
    return this.restService.request<void, PagedResultDto<CurrencyDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/currencies',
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

  get(id: string) {
    return this.restService.request<void, CurrencyDto>(
      {
        method: 'GET',
        url: `/api/transflow/setup/currencies/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  saveBatch(items: UpsertCurrencyDto[]) {
    return this.restService.request<UpsertCurrencyDto[], void>(
      {
        method: 'POST',
        url: '/api/transflow/setup/currencies/batch',
        body: items,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/transflow/setup/currencies/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getStandardCatalog() {
    return this.restService.request<void, CurrencyCatalogDto[]>(
      {
        method: 'GET',
        url: '/api/transflow/setup/currencies/catalog',
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, ListResultDto<CurrencyLookupDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/currencies/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
