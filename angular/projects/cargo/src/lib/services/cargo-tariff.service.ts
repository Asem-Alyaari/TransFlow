import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  BaggagePolicyDto,
  EstimateParcelPriceInputDto,
  ParcelPriceEstimateDto,
  ParcelTariffDto,
  UpdateBaggagePolicyDto,
  UpdateParcelTariffDto,
} from '../models/cargo.model';

@Injectable({
  providedIn: 'root',
})
export class CargoTariffService {
  private readonly restService = inject(RestService);
  apiName = 'Cargo';

  getBaggagePolicies() {
    return this.restService.request<void, BaggagePolicyDto[]>(
      {
        method: 'GET',
        url: '/api/cargo/tariffs/baggage-policies',
      },
      { apiName: this.apiName },
    );
  }

  updateBaggagePolicy(id: string, input: UpdateBaggagePolicyDto) {
    return this.restService.request<UpdateBaggagePolicyDto, BaggagePolicyDto>(
      {
        method: 'PUT',
        url: `/api/cargo/tariffs/baggage-policies/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getParcelTariffs() {
    return this.restService.request<void, ParcelTariffDto[]>(
      {
        method: 'GET',
        url: '/api/cargo/tariffs/parcel-tariffs',
      },
      { apiName: this.apiName },
    );
  }

  updateParcelTariff(id: string, input: UpdateParcelTariffDto) {
    return this.restService.request<UpdateParcelTariffDto, ParcelTariffDto>(
      {
        method: 'PUT',
        url: `/api/cargo/tariffs/parcel-tariffs/${id}`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  estimateParcelPrice(input: EstimateParcelPriceInputDto) {
    return this.restService.request<EstimateParcelPriceInputDto, ParcelPriceEstimateDto>(
      {
        method: 'POST',
        url: '/api/cargo/tariffs/estimate-parcel-price',
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
