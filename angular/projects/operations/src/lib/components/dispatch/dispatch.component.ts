import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  DailyDispatchDashboardDto,
  DispatchTripDto,
  ReportTripIssueDto,
  TripIssueType,
  TripStatus,
} from '../../models/operations.model';
import { DispatchService } from '../../services/dispatch.service';

@Component({
  selector: 'lib-dispatch',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    ReactiveFormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
    NzIconModule,
    NzSpinModule,
  ],
  templateUrl: './dispatch.component.html',
})
export class DispatchComponent implements OnInit {
  private readonly dispatchService = inject(DispatchService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly tripStatus = TripStatus;
  readonly issueTypeOptions = [
    { value: TripIssueType.Delay, labelKey: 'Operations::Enum:TripIssueType.0' },
    { value: TripIssueType.Breakdown, labelKey: 'Operations::Enum:TripIssueType.1' },
    { value: TripIssueType.Accident, labelKey: 'Operations::Enum:TripIssueType.2' },
    { value: TripIssueType.PassengerIssue, labelKey: 'Operations::Enum:TripIssueType.3' },
    { value: TripIssueType.Other, labelKey: 'Operations::Enum:TripIssueType.4' },
  ];

  readonly selectedDate = signal<string>(new Date().toISOString().slice(0, 10));
  readonly loading = signal(false);
  readonly dashboard = signal<DailyDispatchDashboardDto | null>(null);

  // Report Issue Modal
  readonly isIssueModalOpen = signal(false);
  readonly reportingTripId = signal<string | null>(null);
  readonly reportingTripCode = signal<string>('');
  readonly isReporting = signal(false);

  issueForm = this.fb.nonNullable.group({
    type: [TripIssueType.Delay, [Validators.required]],
    description: ['', [Validators.required, Validators.maxLength(1000)]],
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

    this.dispatchService.getDailyDashboard(this.selectedDate()).subscribe({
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

  markDeparted(trip: DispatchTripDto): void {
    this.dispatchService.markDeparted(trip.id).subscribe(() => {
      this.message.success(
        this.localization.instant('Operations::Dispatch:DepartedSuccess', trip.tripCode),
      );
      this.loadDashboard();
    });
  }

  markArrived(trip: DispatchTripDto): void {
    this.dispatchService.markArrived(trip.id).subscribe(() => {
      this.message.success(
        this.localization.instant('Operations::Dispatch:ArrivedSuccess', trip.tripCode),
      );
      this.loadDashboard();
    });
  }

  openIssueModal(trip: DispatchTripDto): void {
    this.reportingTripId.set(trip.id);
    this.reportingTripCode.set(trip.tripCode);
    this.issueForm.reset({
      type: TripIssueType.Delay,
      description: '',
    });
    this.isIssueModalOpen.set(true);
    this.cdr.markForCheck();
  }

  submitIssue(): void {
    if (this.issueForm.invalid || !this.reportingTripId()) {
      Object.values(this.issueForm.controls).forEach(c => {
        c.markAsDirty();
        c.updateValueAndValidity();
      });
      return;
    }

    const payload: ReportTripIssueDto = this.issueForm.getRawValue();
    this.isReporting.set(true);
    this.cdr.markForCheck();

    this.dispatchService.reportIssue(this.reportingTripId()!, payload).subscribe({
      next: () => {
        this.isReporting.set(false);
        this.isIssueModalOpen.set(false);
        this.message.success(
          this.localization.instant('Operations::Dispatch:IssueReportedSuccess'),
        );
        this.loadDashboard();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isReporting.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  getStatusMeta(status: TripStatus): { labelKey: string; color: string } {
    switch (status) {
      case TripStatus.Scheduled:
        return { labelKey: 'Operations::Enum:TripStatus.Dispatch.0', color: 'orange' };
      case TripStatus.Running:
        return { labelKey: 'Operations::Enum:TripStatus.Dispatch.1', color: 'blue' };
      case TripStatus.Completed:
        return { labelKey: 'Operations::Enum:TripStatus.Dispatch.2', color: 'green' };
      case TripStatus.Cancelled:
        return { labelKey: 'Operations::Enum:TripStatus.Dispatch.3', color: 'red' };
    }
  }

  getOccupancyClass(percent: number): string {
    if (percent >= 75) return 'bg-emerald-100 text-emerald-800';
    if (percent >= 40) return 'bg-blue-100 text-blue-800';
    return 'bg-amber-100 text-amber-800';
  }

  getTimelineDotClass(status: TripStatus, isIssue: boolean): string {
    if (isIssue) return 'bg-red-500 ring-4 ring-red-100';
    switch (status) {
      case TripStatus.Completed:
        return 'bg-emerald-500 ring-4 ring-emerald-100';
      case TripStatus.Running:
        return 'bg-blue-500 ring-4 ring-blue-100';
      case TripStatus.Cancelled:
        return 'bg-red-400 ring-4 ring-red-100';
      default:
        return 'bg-slate-400 ring-4 ring-slate-100';
    }
  }
}
