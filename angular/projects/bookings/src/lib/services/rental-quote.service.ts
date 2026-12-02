import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  FleetVehicleLookupDto,
  RentalQuoteDto,
  RentalRequestDto,
  RfqStatus,
  SubmitRentalQuoteDto,
} from '../models/bookings.model';

@Injectable({
  providedIn: 'root',
})
export class RentalQuoteService {
  private readonly restService = inject(RestService);
  apiName = 'Bookings';

  getRequests(status?: RfqStatus) {
    return this.restService.request<void, RentalRequestDto[]>(
      {
        method: 'GET',
        url: '/api/bookings/quotes/requests',
        params: {
          status: status ?? undefined,
        },
      },
      { apiName: this.apiName },
    );
  }

  getRequest(id: string) {
    return this.restService.request<void, RentalRequestDto>(
      {
        method: 'GET',
        url: `/api/bookings/quotes/requests/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  submitQuote(requestId: string, input: SubmitRentalQuoteDto) {
    return this.restService.request<SubmitRentalQuoteDto, RentalQuoteDto>(
      {
        method: 'POST',
        url: `/api/bookings/quotes/requests/${requestId}/quotes`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getActiveVehiclesLookup() {
    return this.restService.request<void, FleetVehicleLookupDto[]>(
      {
        method: 'GET',
        url: '/api/bookings/quotes/vehicles-lookup',
      },
      { apiName: this.apiName },
    );
  }
}
