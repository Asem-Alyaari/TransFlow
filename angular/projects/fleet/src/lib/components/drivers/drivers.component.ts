import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  LocalizationPipe,
  LocalizationService,
  PermissionDirective,
} from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  CreateUpdateDriverDto,
  DriverDto,
  DriverStatus,
} from '../../models/driver.model';
import { DriverService } from '../../services/driver.service';

@Component({
  selector: 'lib-drivers',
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
    NzPopconfirmModule,
    NzIconModule,
    NzTooltipModule,
  ],
  templateUrl: './drivers.component.html',
})
export class DriversComponent implements OnInit {
  private readonly driverService = inject(DriverService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly driverStatus = DriverStatus;
  readonly statusOptions: { value: DriverStatus; labelKey: string; color: string }[] = [
    { value: DriverStatus.Active, labelKey: 'Fleet::Enum:DriverStatus.0', color: 'success' },
    { value: DriverStatus.Inactive, labelKey: 'Fleet::Enum:DriverStatus.1', color: 'default' },
  ];

  // Signals
  readonly drivers = signal<DriverDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly pageIndex = signal<number>(1);
  readonly pageSize = signal<number>(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal<string>('');
  readonly selectedStatus = signal<DriverStatus | undefined>(undefined);

  readonly isModalOpen = signal<boolean>(false);
  readonly isSaving = signal<boolean>(false);
  readonly editingDriverId = signal<string | undefined>(undefined);

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    phoneNumber: ['', [Validators.required, Validators.maxLength(32)]],
    licenseNumber: ['', [Validators.required, Validators.maxLength(64)]],
    status: [DriverStatus.Active, [Validators.required]],
  });

  ngOnInit(): void {
    this.loadDrivers();
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    const sortVal = activeSort
      ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
      : undefined;
    this.sorting.set(sortVal);
    this.loadDrivers();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadDrivers();
  }

  onStatusFilterChange(status: DriverStatus | undefined): void {
    this.selectedStatus.set(status);
    this.pageIndex.set(1);
    this.loadDrivers();
  }

  loadDrivers(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.driverService
      .getList({
        filter: this.filter().trim() || undefined,
        status: this.selectedStatus(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.drivers.set(res.items ?? []);
          this.totalCount.set(res.totalCount ?? 0);
          this.loading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openCreateModal(): void {
    this.editingDriverId.set(undefined);
    this.form.reset({
      name: '',
      phoneNumber: '',
      licenseNumber: '',
      status: DriverStatus.Active,
    });
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  openEditModal(driver: DriverDto): void {
    this.editingDriverId.set(driver.id);
    this.form.reset({
      name: driver.name,
      phoneNumber: driver.phoneNumber,
      licenseNumber: driver.licenseNumber,
      status: driver.status,
    });
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  closeModal(): void {
    this.isModalOpen.set(false);
    this.cdr.markForCheck();
  }

  save(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(control => {
        control.markAsDirty();
        control.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    const payload: CreateUpdateDriverDto = this.form.getRawValue();
    this.isSaving.set(true);
    this.cdr.markForCheck();

    const currentEditId = this.editingDriverId();
    const request$ = currentEditId
      ? this.driverService.update(currentEditId, payload)
      : this.driverService.create(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.isModalOpen.set(false);
        const msgKey = currentEditId
          ? 'Fleet::UpdatedSuccessfully'
          : 'Fleet::CreatedSuccessfully';
        this.message.success(this.localization.instant(msgKey));
        this.loadDrivers();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  toggleStatus(driver: DriverDto): void {
    const nextStatus =
      driver.status === DriverStatus.Active ? DriverStatus.Inactive : DriverStatus.Active;
    this.driverService.updateStatus(driver.id, { status: nextStatus }).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Fleet::StatusUpdatedSuccessfully'));
        this.loadDrivers();
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      },
    });
  }

  delete(driver: DriverDto): void {
    this.driverService.delete(driver.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Fleet::DeletedSuccessfully'));
        this.loadDrivers();
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      },
    });
  }

  getStatusMeta(status: DriverStatus) {
    return (
      this.statusOptions.find(opt => opt.value === status) ?? this.statusOptions[0]
    );
  }
}
