import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocalizationPipe, LocalizationService } from '@abp/ng.core';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzCardModule } from 'ng-zorro-antd/card';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzProgressModule } from 'ng-zorro-antd/progress';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  DashboardNotificationDto,
  OperatorDashboardDto,
  TripStatus,
} from './models/operator-dashboard.model';
import { OperatorDashboardService } from './services/operator-dashboard.service';

interface TripStatusMeta {
  labelKey: string;
  color: string;
  icon: string;
  spin?: boolean;
}

const STATUS_MAP: Record<TripStatus, TripStatusMeta> = {
  [TripStatus.Completed]: { labelKey: '::Dashboard:TripStatus.2', color: 'green', icon: 'check-circle' },
  [TripStatus.Running]: { labelKey: '::Dashboard:TripStatus.1', color: 'blue', icon: 'sync', spin: true },
  [TripStatus.Scheduled]: { labelKey: '::Dashboard:TripStatus.0', color: 'orange', icon: 'clock-circle' },
  [TripStatus.Cancelled]: { labelKey: '::Dashboard:TripStatus.3', color: 'red', icon: 'close-circle' },
};

@Component({
  selector: 'app-operator-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    LocalizationPipe,
    NzAlertModule,
    NzBadgeModule,
    NzCardModule,
    NzIconModule,
    NzProgressModule,
    NzSpinModule,
    NzStatisticModule,
    NzTableModule,
    NzTagModule,
  ],
  templateUrl: './operator-dashboard.component.html',
})
export class OperatorDashboardComponent implements OnInit {
  private readonly dashboardService = inject(OperatorDashboardService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly selectedDate = signal<string>(this.formatTodayDate());
  readonly loading = signal<boolean>(false);
  readonly dashboard = signal<OperatorDashboardDto | null>(null);

  readonly lowOccupancyBannerTitle = computed(() => {
    const trips = this.dashboard()?.lowOccupancyTrips ?? [];
    if (trips.length === 1) {
      return this.localization.instant('::Dashboard:LowOccupancyBannerSingle');
    }
    return this.localization.instant('::Dashboard:LowOccupancyBannerMultiple', String(trips.length));
  });

  readonly lowOccupancyBannerDescription = computed(() => {
    const trips = this.dashboard()?.lowOccupancyTrips ?? [];
    return trips
      .map(t => `${t.tripCode} (${t.routeName} — ${t.occupancyPercent}%)`)
      .join(' • ');
  });

  ngOnInit(): void {
    this.loadDashboard();
  }

  onDateChange(date: string): void {
    if (!date) return;
    this.selectedDate.set(date);
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.dashboardService.get(this.selectedDate()).subscribe({
      next: data => {
        this.dashboard.set(data);
        this.loading.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  getStatusMeta(status: TripStatus): TripStatusMeta {
    return STATUS_MAP[status] ?? STATUS_MAP[TripStatus.Scheduled];
  }

  getProgressStatus(percent: number): 'exception' | 'normal' | 'success' {
    if (percent < 40) return 'exception';
    if (percent >= 75) return 'success';
    return 'normal';
  }

  getNotificationMeta(notification: DashboardNotificationDto): {
    containerClass: string;
    icon: string;
    iconClass: string;
    badgeColor: string;
    badgeLabelKey: string;
  } {
    switch (notification.severity) {
      case 'error':
        return {
          containerClass: 'border-red-200 bg-red-50/50',
          icon: 'close-circle',
          iconClass: 'text-red-600',
          badgeColor: 'red',
          badgeLabelKey: '::Dashboard:SeverityCritical',
        };
      case 'warning':
        return {
          containerClass: 'border-amber-200 bg-amber-50/50',
          icon: 'warning',
          iconClass: 'text-amber-600',
          badgeColor: 'orange',
          badgeLabelKey: '::Dashboard:SeverityWarning',
        };
      default:
        return {
          containerClass: 'border-blue-200 bg-blue-50/50',
          icon: 'info-circle',
          iconClass: 'text-blue-600',
          badgeColor: 'blue',
          badgeLabelKey: '::Dashboard:SeverityInfo',
        };
    }
  }

  private formatTodayDate(): string {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
