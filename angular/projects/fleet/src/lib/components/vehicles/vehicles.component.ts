import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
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
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  CreateUpdateVehicleDto,
  VehicleDto,
  VehicleStatus,
} from '../../models/vehicle.model';
import { VehicleService } from '../../services/vehicle.service';

@Component({
  selector: 'lib-vehicles',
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
    NzInputNumberModule,
    NzSelectModule,
    NzPopconfirmModule,
    NzDropDownModule,
    NzIconModule,
    NzTooltipModule,
  ],
  templateUrl: './vehicles.component.html',
})
export class VehiclesComponent implements OnInit {
  private readonly vehicleService = inject(VehicleService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly vehicleStatus = VehicleStatus;
  readonly statusOptions: { value: VehicleStatus; labelKey: string; color: string }[] = [
    { value: VehicleStatus.Available, labelKey: 'Fleet::Enum:VehicleStatus.0', color: 'success' },
    { value: VehicleStatus.OnTrip, labelKey: 'Fleet::Enum:VehicleStatus.1', color: 'processing' },
    { value: VehicleStatus.Maintenance, labelKey: 'Fleet::Enum:VehicleStatus.2', color: 'warning' },
  ];

  // Signals
  readonly vehicles = signal<VehicleDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly pageIndex = signal<number>(1);
  readonly pageSize = signal<number>(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal<string>('');
  readonly selectedStatus = signal<VehicleStatus | undefined>(undefined);

  readonly availableCount = computed(
    () => this.vehicles().filter(v => v.status === VehicleStatus.Available).length,
  );
  readonly onTripCount = computed(
    () => this.vehicles().filter(v => v.status === VehicleStatus.OnTrip).length,
  );
  readonly maintenanceCount = computed(
    () => this.vehicles().filter(v => v.status === VehicleStatus.Maintenance).length,
  );

  readonly isModalOpen = signal<boolean>(false);
  readonly isSaving = signal<boolean>(false);
  readonly editingVehicleId = signal<string | undefined>(undefined);

  form = this.fb.nonNullable.group({
    plateNumber: ['', [Validators.required, Validators.maxLength(32)]],
    type: ['', [Validators.required, Validators.maxLength(64)]],
    capacity: [1, [Validators.required, Validators.min(0.01)]],
    status: [VehicleStatus.Available, [Validators.required]],
  });

  ngOnInit(): void {
    this.loadVehicles();
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    const sortVal = activeSort
      ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
      : undefined;
    this.sorting.set(sortVal);
    this.loadVehicles();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadVehicles();
  }

  onStatusFilterChange(status: VehicleStatus | undefined): void {
    this.selectedStatus.set(status);
    this.pageIndex.set(1);
    this.loadVehicles();
  }

  loadVehicles(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.vehicleService
      .getList({
        filter: this.filter().trim() || undefined,
        status: this.selectedStatus(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.vehicles.set(res.items ?? []);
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
    this.editingVehicleId.set(undefined);
    this.form.reset({
      plateNumber: '',
      type: '',
      capacity: 1,
      status: VehicleStatus.Available,
    });
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  openEditModal(vehicle: VehicleDto): void {
    this.editingVehicleId.set(vehicle.id);
    this.form.reset({
      plateNumber: vehicle.plateNumber,
      type: vehicle.type,
      capacity: vehicle.capacity,
      status: vehicle.status,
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

    const payload: CreateUpdateVehicleDto = this.form.getRawValue();
    this.isSaving.set(true);
    this.cdr.markForCheck();

    const currentEditId = this.editingVehicleId();
    const request$ = currentEditId
      ? this.vehicleService.update(currentEditId, payload)
      : this.vehicleService.create(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.isModalOpen.set(false);
        const msgKey = currentEditId
          ? 'Fleet::UpdatedSuccessfully'
          : 'Fleet::CreatedSuccessfully';
        this.message.success(this.localization.instant(msgKey));
        this.loadVehicles();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  changeStatus(vehicle: VehicleDto, status: VehicleStatus): void {
    if (vehicle.status === status) {
      return;
    }
    this.vehicleService.updateStatus(vehicle.id, { status }).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Fleet::StatusUpdatedSuccessfully'));
        this.loadVehicles();
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      },
    });
  }

  delete(vehicle: VehicleDto): void {
    this.vehicleService.delete(vehicle.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Fleet::DeletedSuccessfully'));
        this.loadVehicles();
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      },
    });
  }

  getStatusMeta(status: VehicleStatus) {
    return (
      this.statusOptions.find(opt => opt.value === status) ?? this.statusOptions[0]
    );
  }
}
