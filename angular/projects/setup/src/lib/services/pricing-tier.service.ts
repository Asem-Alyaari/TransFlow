import { Injectable, inject } from '@angular/core';
import { ListResultDto, PagedResultDto, RestService } from '@abp/ng.core';
import {
  CreatePricingTierDto,
  GetPricingTiersInput,
  PricingTierDto,
  PricingTierLookupDto,
  UpdatePricingTierDto,
} from '../models/setup.model';

@Injectable({
  providedIn: 'root',
})
export class PricingTierService {
  private readonly restService = inject(RestService);
  apiName = 'TransFlow';

  getList(input: GetPricingTiersInput) {
    return this.restService.request<void, PagedResultDto<PricingTierDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/pricing-tiers',
        params: {
          filter: input.filter,
          isCurrent: input.isCurrent,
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
    return this.restService.request<void, PricingTierDto>(
      {
        method: 'GET',
        url: `/api/transflow/setup/pricing-tiers/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreatePricingTierDto) {
    return this.restService.request<CreatePricingTierDto, PricingTierDto>(
      {
        method: 'POST',
        url: '/api/transflow/setup/pricing-tiers',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  update(id: string, input: UpdatePricingTierDto) {
    return this.restService.request<UpdatePricingTierDto, PricingTierDto>(
      {
        method: 'PUT',
        url: `/api/transflow/setup/pricing-tiers/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  toggleActive(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'PUT',
        url: `/api/transflow/setup/pricing-tiers/${id}/toggle-active`,
      },
      { apiName: this.apiName },
    );
  }

  toggleCurrent(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'PUT',
        url: `/api/transflow/setup/pricing-tiers/${id}/toggle-current`,
      },
      { apiName: this.apiName },
    );
  }

  delete(id: string) {
    return this.restService.request<void, void>(
      {
        method: 'DELETE',
        url: `/api/transflow/setup/pricing-tiers/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  getLookup() {
    return this.restService.request<void, ListResultDto<PricingTierLookupDto>>(
      {
        method: 'GET',
        url: '/api/transflow/setup/pricing-tiers/lookup',
      },
      { apiName: this.apiName },
    );
  }
}
