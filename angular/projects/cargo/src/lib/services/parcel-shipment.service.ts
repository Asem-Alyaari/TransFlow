import { Injectable, inject } from '@angular/core';
import { PagedResultDto, RestService } from '@abp/ng.core';
import {
  AssignParcelToTripDto,
  AvailableTripForCargoDto,
  CancelParcelDto,
  CreateParcelShipmentDto,
  DeliverParcelDto,
  GetParcelsInputDto,
  MarkParcelArrivedDto,
  ParcelShipmentDetailDto,
  ParcelShipmentListDto,
  ReportParcelExceptionDto,
  StationLookupDto,
} from '../models/cargo.model';

@Injectable({
  providedIn: 'root',
})
export class ParcelShipmentService {
  private readonly restService = inject(RestService);
  apiName = 'Cargo';

  getStationsLookup() {
    return this.restService.request<void, StationLookupDto[]>(
      {
        method: 'GET',
        url: '/api/cargo/parcels/stations-lookup',
      },
      { apiName: this.apiName },
    );
  }

  getList(input: GetParcelsInputDto) {
    return this.restService.request<void, PagedResultDto<ParcelShipmentListDto>>(
      {
        method: 'GET',
        url: '/api/cargo/parcels',
        params: {
          filter: input.filter || undefined,
          status: input.status,
          originStationId: input.originStationId || undefined,
          destinationStationId: input.destinationStationId || undefined,
          paymentTerm: input.paymentTerm,
          assignedTripId: input.assignedTripId || undefined,
          sorting: input.sorting,
          skipCount: input.skipCount,
          maxResultCount: input.maxResultCount,
        },
      },
      { apiName: this.apiName },
    );
  }

  get(id: string) {
    return this.restService.request<void, ParcelShipmentDetailDto>(
      {
        method: 'GET',
        url: `/api/cargo/parcels/${id}`,
      },
      { apiName: this.apiName },
    );
  }

  create(input: CreateParcelShipmentDto) {
    return this.restService.request<CreateParcelShipmentDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: '/api/cargo/parcels',
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getAvailableTrips(parcelId: string) {
    return this.restService.request<void, AvailableTripForCargoDto[]>(
      {
        method: 'GET',
        url: `/api/cargo/parcels/${parcelId}/available-trips`,
      },
      { apiName: this.apiName },
    );
  }

  assignToTrip(parcelId: string, input: AssignParcelToTripDto) {
    return this.restService.request<AssignParcelToTripDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/assign-trip`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  unassignFromTrip(parcelId: string) {
    return this.restService.request<void, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/unassign-trip`,
      },
      { apiName: this.apiName },
    );
  }

  markInTransit(parcelId: string) {
    return this.restService.request<void, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/mark-in-transit`,
      },
      { apiName: this.apiName },
    );
  }

  markArrived(parcelId: string, input: MarkParcelArrivedDto) {
    return this.restService.request<MarkParcelArrivedDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/mark-arrived`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  deliver(parcelId: string, input: DeliverParcelDto) {
    return this.restService.request<DeliverParcelDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/deliver`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  reportException(parcelId: string, input: ReportParcelExceptionDto) {
    return this.restService.request<ReportParcelExceptionDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/report-exception`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  cancel(parcelId: string, input: CancelParcelDto) {
    return this.restService.request<CancelParcelDto, ParcelShipmentDetailDto>(
      {
        method: 'POST',
        url: `/api/cargo/parcels/${parcelId}/cancel`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }
}
