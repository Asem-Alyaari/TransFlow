import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import {
  DailyDispatchDashboardDto,
  DispatchTripDto,
  ReportTripIssueDto,
  TripIssueDto,
} from '../models/operations.model';

@Injectable({
  providedIn: 'root',
})
export class DispatchService {
  private readonly restService = inject(RestService);
  apiName = 'Operations';

  getDailyDashboard(date?: string) {
    return this.restService.request<void, DailyDispatchDashboardDto>(
      {
        method: 'GET',
        url: '/api/operations/dispatch/daily-dashboard',
        params: date ? { date } : undefined,
      },
      { apiName: this.apiName },
    );
  }

  markDeparted(tripId: string) {
    return this.restService.request<void, DispatchTripDto>(
      {
        method: 'POST',
        url: `/api/operations/dispatch/${tripId}/depart`,
      },
      { apiName: this.apiName },
    );
  }

  markArrived(tripId: string) {
    return this.restService.request<void, DispatchTripDto>(
      {
        method: 'POST',
        url: `/api/operations/dispatch/${tripId}/arrive`,
      },
      { apiName: this.apiName },
    );
  }

  reportIssue(tripId: string, input: ReportTripIssueDto) {
    return this.restService.request<ReportTripIssueDto, TripIssueDto>(
      {
        method: 'POST',
        url: `/api/operations/dispatch/${tripId}/report-issue`,
        body: input,
      },
      { apiName: this.apiName },
    );
  }

  getIssues(tripId: string) {
    return this.restService.request<void, TripIssueDto[]>(
      {
        method: 'GET',
        url: `/api/operations/dispatch/${tripId}/issues`,
      },
      { apiName: this.apiName },
    );
  }
}
