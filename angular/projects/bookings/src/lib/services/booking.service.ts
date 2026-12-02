import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  BookingDetailDto,
  BookingListDto,
  BookingModificationOptionsDto,
  CancelBookingDto,
  CancellationPreviewDto,
  GetBookingsInputDto,
  ModifyBookingDto,
} from '../models/bookings.model';

@Injectable({
  providedIn: 'root',
})
export class BookingService {
  private readonly restService = inject(RestService);
  apiName = 'Bookings';

  getList(input: GetBookingsInputDto) {
    return this.restService.request<void, PagedResultDto<BookingListDto>>(
      {
        method: 'GET',
        url: '/api/bookings/tickets',
        params: {
          filter: input.filter,
          status: input.status,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  get(id: string) {
    return this.restService.request<void, BookingDetailDto>(
      {
        method: 'GET',
        url: `/api/bookings/tickets/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  previewCancellation(id: string) {
    return this.restService.request<void, CancellationPreviewDto>(
      {
        method: 'GET',
        url: `/api/bookings/tickets/${id}/cancellation-preview`,
      },
      { apiName: this.apiName },
    );
  }

  cancel(id: string, input: CancelBookingDto) {
    return this.restService.request<CancelBookingDto, BookingDetailDto>(
      {
        method: 'POST',
        url: `/api/bookings/tickets/${id}/cancel`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getModificationOptions(id: string) {
    return this.restService.request<void, BookingModificationOptionsDto>(
      {
        method: 'GET',
        url: `/api/bookings/tickets/${id}/modification-options`,
      },
      { apiName: this.apiName },
    );
  }

  modify(id: string, input: ModifyBookingDto) {
    return this.restService.request<ModifyBookingDto, BookingDetailDto>(
      {
        method: 'POST',
        url: `/api/bookings/tickets/${id}/modify`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
