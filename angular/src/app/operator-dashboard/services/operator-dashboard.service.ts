import { Injectable, inject } from '@angular/core';
import { RestService } from '@abp/ng.core';
import { OperatorDashboardDto } from '../models/operator-dashboard.model';

@Injectable({
  providedIn: 'root',
})
export class OperatorDashboardService {
  private readonly restService = inject(RestService);
  apiName = 'default';

  get(date?: string) {
    return this.restService.request<void, OperatorDashboardDto>(
      {
        method: 'GET',
        url: '/api/app/operator-dashboard',
        params: date ? { date } : undefined,
      },
      { apiName: this.apiName },
    );
  }
}
