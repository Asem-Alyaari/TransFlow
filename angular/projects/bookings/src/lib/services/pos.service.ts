import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  BookingDetailDto,
  IssuePosTicketDto,
  PosPricePreviewDto,
  PosPricePreviewInputDto,
  PosSeatMapDto,
  PosTripSearchInputDto,
  PosTripSearchResultDto,
  StationLookupDto,
} from '../models/bookings.model';

@Injectable({
  providedIn: 'root',
})
export class PosService {
  private readonly restService = inject(RestService);
  apiName = 'Bookings';

  getStationsLookup() {
    return this.restService.request<void, StationLookupDto[]>(
      {
        method: 'GET',
        url: '/api/bookings/pos/stations-lookup',
      },
      { apiName: this.apiName },
    );
  }

  searchTrips(input: PosTripSearchInputDto) {
    return this.restService.request<void, PosTripSearchResultDto[]>(
      {
        method: 'GET',
        url: '/api/bookings/pos/search-trips',
        params: {
          fromStationId: input.fromStationId,
          toStationId: input.toStationId,
          date: input.date,
          requiredSeats: input.requiredSeats ?? 1,
        },
      },
      { apiName: this.apiName },
    );
  }

  getSeatMap(tripId: string, fromStationId: string, toStationId: string) {
    return this.restService.request<void, PosSeatMapDto>(
      {
        method: 'GET',
        url: '/api/bookings/pos/seat-map',
        params: {
          tripId,
          fromStationId,
          toStationId,
        },
      },
      { apiName: this.apiName },
    );
  }

  previewPrice(input: PosPricePreviewInputDto) {
    return this.restService.request<PosPricePreviewInputDto, PosPricePreviewDto>(
      {
        method: 'POST',
        url: '/api/bookings/pos/preview-price',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  issueTicket(input: IssuePosTicketDto) {
    return this.restService.request<IssuePosTicketDto, BookingDetailDto>(
      {
        method: 'POST',
        url: '/api/bookings/pos/issue',
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
