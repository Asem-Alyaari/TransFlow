import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  BaggageExcessCalculationDto,
  BaggagePnrLookupResultDto,
  CalculateBaggageExcessInputDto,
  CheckInBaggageDto,
  GetBaggageListInputDto,
  PassengerBaggageDto,
  UpdateBaggageStatusDto,
} from '../models/cargo.model';

@Injectable({
  providedIn: 'root',
})
export class PassengerBaggageService {
  private readonly restService = inject(RestService);
  apiName = 'Cargo';

  lookupByPnr(pnr: string) {
    return this.restService.request<void, BaggagePnrLookupResultDto>(
      {
        method: 'GET',
        url: `/api/cargo/baggage/lookup-pnr/${encodeURIComponent(pnr.trim())}`,
      },
      { apiName: this.apiName },
    );
  }

  calculateExcess(input: CalculateBaggageExcessInputDto) {
    return this.restService.request<CalculateBaggageExcessInputDto, BaggageExcessCalculationDto>(
      {
        method: 'POST',
        url: '/api/cargo/baggage/calculate-excess',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  checkIn(input: CheckInBaggageDto) {
    return this.restService.request<CheckInBaggageDto, PassengerBaggageDto>(
      {
        method: 'POST',
        url: '/api/cargo/baggage/check-in',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetBaggageListInputDto) {
    return this.restService.request<void, PagedResultDto<PassengerBaggageDto>>(
      {
        method: 'GET',
        url: '/api/cargo/baggage',
        params: {
          filter: input.filter || undefined,
          tripId: input.tripId || undefined,
          status: input.status,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  updateStatus(id: string, input: UpdateBaggageStatusDto) {
    return this.restService.request<UpdateBaggageStatusDto, PassengerBaggageDto>(
      {
        method: 'POST',
        url: `/api/cargo/baggage/${id}/status`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
