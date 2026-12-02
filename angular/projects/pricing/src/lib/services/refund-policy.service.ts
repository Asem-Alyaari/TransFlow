import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  CalculateRefundInputDto,
  RefundCalculationDto,
  RefundPolicyDto,
  SaveRefundPolicyDto,
} from '../models/pricing.model';

@Injectable({
  providedIn: 'root',
})
export class RefundPolicyService {
  private readonly restService = inject(RestService);
  apiName = 'Pricing';

  getActivePolicy() {
    return this.restService.request<void, RefundPolicyDto>(
      {
        method: 'GET',
        url: '/api/pricing/refund-policies/active',
      },
      { apiName: this.apiName },
    );
  }

  saveAndActivate(input: SaveRefundPolicyDto) {
    return this.restService.request<SaveRefundPolicyDto, RefundPolicyDto>(
      {
        method: 'PUT',
        url: '/api/pricing/refund-policies/save-and-activate',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  calculateRefund(input: CalculateRefundInputDto) {
    return this.restService.request<CalculateRefundInputDto, RefundCalculationDto>(
      {
        method: 'POST',
        url: '/api/pricing/refund-policies/calculate',
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
