import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import { CreateUpdateSeasonalFactorDto, SeasonalFactorDto } from '../models/pricing.model';

@Injectable({
  providedIn: 'root',
})
export class SeasonalFactorService {
  private readonly restService = inject(RestService);
  apiName = 'Pricing';

  getList() {
    return this.restService.request<void, SeasonalFactorDto[]>(
      {
        method: 'GET',
        url: '/api/pricing/seasons',
      },
      { apiName: this.apiName },
    );
  }

  getActiveList() {
    return this.restService.request<void, SeasonalFactorDto[]>(
      {
        method: 'GET',
        url: '/api/pricing/seasons/active',
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateUpdateSeasonalFactorDto) {
    return this.restService.request<CreateUpdateSeasonalFactorDto, SeasonalFactorDto>(
      {
        method: 'POST',
        url: '/api/pricing/seasons',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: CreateUpdateSeasonalFactorDto) {
    return this.restService.request<CreateUpdateSeasonalFactorDto, SeasonalFactorDto>(
      {
        method: 'PUT',
        url: `/api/pricing/seasons/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, SeasonalFactorDto>(
      {
        method: 'POST',
        url: `/api/pricing/seasons/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/pricing/seasons/${id}`,
      },
      { apiName: this.apiName },
    );
  }
}
