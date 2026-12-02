import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  AutoGeneratePricingDto,
  BulkAdjustPricingDto,
  FareClass,
  PricingPreviewDto,
  RoutePricingLookupDto,
  RoutePricingMatrixDto,
  SavePricingMatrixDto,
} from '../models/pricing.model';

@Injectable({
  providedIn: 'root',
})
export class RoutePricingService {
  private readonly restService = inject(RestService);
  apiName = 'Pricing';

  getRoutesLookup() {
    return this.restService.request<void, RoutePricingLookupDto[]>(
      {
        method: 'GET',
        url: '/api/pricing/routes/lookup',
      },
      { apiName: this.apiName },
    );
  }

  getByRoute(routeId: string) {
    return this.restService.request<void, RoutePricingMatrixDto>(
      {
        method: 'GET',
        url: `/api/pricing/routes/${routeId}`,
      },
      { apiName: this.apiName },
    );
  }

  autoGenerate(input: AutoGeneratePricingDto) {
    return this.restService.request<AutoGeneratePricingDto, RoutePricingMatrixDto>(
      {
        method: 'POST',
        url: '/api/pricing/routes/auto-generate',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  saveMatrix(input: SavePricingMatrixDto) {
    return this.restService.request<SavePricingMatrixDto, RoutePricingMatrixDto>(
      {
        method: 'PUT',
        url: '/api/pricing/routes/save-matrix',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  activate(routeId: string) {
    return this.restService.request<void, RoutePricingMatrixDto>(
      {
        method: 'POST',
        url: `/api/pricing/routes/${routeId}/activate`,
      },
      { apiName: this.apiName },
    );
  }

  applyBulkAdjustment(input: BulkAdjustPricingDto) {
    return this.restService.request<BulkAdjustPricingDto, RoutePricingMatrixDto>(
      {
        method: 'POST',
        url: '/api/pricing/routes/bulk-adjust',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getPreview(routeId: string, seasonalFactorId?: string, classes?: FareClass[]) {
    return this.restService.request<void, PricingPreviewDto>(
      {
        method: 'GET',
        url: `/api/pricing/routes/${routeId}/preview`,
        params: {
          seasonalFactorId: seasonalFactorId || undefined,
          classes: classes && classes.length > 0 ? classes : undefined,
        },
      },
      { apiName: this.apiName },
    );
  }
}
