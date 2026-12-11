import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormsModule,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import {
  LocalizationPipe,
  LocalizationService,
  PermissionDirective,
} from '@abp/ng.core';
import { SeatMapComponent } from '@trans-flow/bookings';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDatePickerModule } from 'ng-zorro-antd/date-picker';
import { NzDividerModule } from 'ng-zorro-antd/divider';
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
import { DriverLookupDto } from '../../models/driver.model';
import { VehicleGroupLookupDto } from '../../models/vehicle-group.model';
import {
  CreateUpdateVehicleDto,
  VehicleDto,
  VehicleStatus,
} from '../../models/vehicle.model';
import { VehicleGroupService } from '../../services/vehicle-group.service';
import { VehicleService } from '../../services/vehicle.service';

function distinctDriversValidator(group: AbstractControl): ValidationErrors | null {
  const primary = group.get('primaryDefaultDriverId')?.value;
  const secondary = group.get('secondaryDefaultDriverId')?.value;
  if (primary && secondary && primary === secondary) {
    return { sameDriver: true };
  }
  return null;
}

@Component({
  selector: 'lib-vehicles',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    ReactiveFormsModule,
    LocalizationPipe,
    PermissionDirective,
    SeatMapComponent,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzDatePickerModule,
    NzDividerModule,
    NzPopconfirmModule,
    NzDropDownModule,
    NzIconModule,
    NzTooltipModule,
    NzAlertModule,
  ],
  templateUrl: './vehicles.component.html',
})
export class VehiclesComponent implements OnInit {
  private readonly vehicleService = inject(VehicleService);
  private readonly vehicleGroupService = inject(VehicleGroupService);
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

  readonly yearOptions: number[] = (() => {
    const maxYear = new Date().getFullYear() + 1;
    const years: number[] = [];
    for (let y = maxYear; y >= 1995; y--) {
      years.push(y);
    }
    return years;
  })();

  // Signals
  readonly vehicles = signal<VehicleDto[]>([]);
  readonly vehicleGroups = signal<VehicleGroupLookupDto[]>([]);
  readonly primaryDriverOptions = signal<DriverLookupDto[]>([]);
  readonly secondaryDriverOptions = signal<DriverLookupDto[]>([]);
  readonly searchingPrimaryDrivers = signal<boolean>(false);
  readonly searchingSecondaryDrivers = signal<boolean>(false);

  readonly totalCount = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly pageIndex = signal<number>(1);
  readonly pageSize = signal<number>(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal<string>('');
  readonly selectedStatus = signal<VehicleStatus | undefined>(undefined);
  readonly selectedGroupFilter = signal<string | undefined>(undefined);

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

  // Seat Map Preview Modal
  readonly isSeatMapModalOpen = signal<boolean>(false);
  readonly previewVehicle = signal<VehicleDto | null>(null);

  // Selected group helper for form badge
  readonly selectedFormGroupId = signal<string>('');
  readonly selectedFormGroup = computed(() =>
    this.vehicleGroups().find(g => g.id === this.selectedFormGroupId()) ?? null,
  );

  readonly form = this.fb.group(
    {
      vehicleNumber: this.fb.nonNullable.control('', [
        Validators.required,
        Validators.maxLength(32),
      ]),
      name: this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(128)]),
      foreignName: this.fb.nonNullable.control('', [Validators.maxLength(128)]),
      vehicleGroupId: this.fb.nonNullable.control('', [Validators.required]),
      description: this.fb.nonNullable.control('', [Validators.maxLength(500)]),
      foreignDescription: this.fb.nonNullable.control('', [Validators.maxLength(500)]),
      model: this.fb.nonNullable.control('', [Validators.required, Validators.maxLength(128)]),
      odometer: this.fb.nonNullable.control(0, [Validators.required, Validators.min(0)]),
      plateNumber: this.fb.nonNullable.control('', [
        Validators.required,
        Validators.maxLength(32),
      ]),
      adminNumber: this.fb.nonNullable.control('', [Validators.maxLength(64)]),
      manufactureYear: this.fb.nonNullable.control(new Date().getFullYear(), [
        Validators.required,
        Validators.min(1980),
        Validators.max(2035),
      ]),
      status: this.fb.nonNullable.control(VehicleStatus.Available, [Validators.required]),
      statusDescription: this.fb.nonNullable.control('', [Validators.maxLength(300)]),
      foreignStatusDescription: this.fb.nonNullable.control('', [Validators.maxLength(300)]),
      costCenter: this.fb.nonNullable.control('', [Validators.maxLength(128)]),
      maxCargoWeightKg: this.fb.control<number | null>(1500, [Validators.min(0.01)]),
      licenseExpiry: this.fb.control<Date | null>(null),
      primaryDefaultDriverId: this.fb.control<string | null>(null),
      secondaryDefaultDriverId: this.fb.control<string | null>(null),
    },
    { validators: distinctDriversValidator },
  );

  ngOnInit(): void {
    this.form.controls.vehicleGroupId.valueChanges.subscribe(val => {
      this.selectedFormGroupId.set(val || '');
    });

    this.loadVehicleGroupsLookup();
    this.loadInitialDrivers();
    this.loadVehicles();
  }

  loadVehicleGroupsLookup(): void {
    this.vehicleGroupService.getLookup().subscribe({
      next: list => {
        this.vehicleGroups.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  loadInitialDrivers(): void {
    this.vehicleService.searchDriversLookup().subscribe({
      next: list => {
        this.primaryDriverOptions.set(list ?? []);
        this.secondaryDriverOptions.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  onSearchPrimaryDrivers(term: string): void {
    this.searchingPrimaryDrivers.set(true);
    this.vehicleService.searchDriversLookup(term).subscribe({
      next: list => {
        this.primaryDriverOptions.set(list ?? []);
        this.searchingPrimaryDrivers.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.searchingPrimaryDrivers.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onSearchSecondaryDrivers(term: string): void {
    this.searchingSecondaryDrivers.set(true);
    this.vehicleService.searchDriversLookup(term).subscribe({
      next: list => {
        this.secondaryDriverOptions.set(list ?? []);
        this.searchingSecondaryDrivers.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.searchingSecondaryDrivers.set(false);
        this.cdr.markForCheck();
      },
    });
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

  onGroupFilterChange(groupId: string | undefined): void {
    this.selectedGroupFilter.set(groupId);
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
        vehicleGroupId: this.selectedGroupFilter(),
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
    this.loadVehicleGroupsLookup();
    this.loadInitialDrivers();
    this.editingVehicleId.set(undefined);
    this.selectedFormGroupId.set('');
    this.form.reset({
      vehicleNumber: '',
      name: '',
      foreignName: '',
      vehicleGroupId: '',
      description: '',
      foreignDescription: '',
      model: '',
      odometer: 0,
      plateNumber: '',
      adminNumber: '',
      manufactureYear: new Date().getFullYear(),
      status: VehicleStatus.Available,
      statusDescription: '',
      foreignStatusDescription: '',
      costCenter: '',
      maxCargoWeightKg: 1500,
      licenseExpiry: null,
      primaryDefaultDriverId: null,
      secondaryDefaultDriverId: null,
    });
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  openEditModal(vehicle: VehicleDto): void {
    this.loadVehicleGroupsLookup();
    this.loadInitialDrivers();
    this.editingVehicleId.set(vehicle.id);
    this.selectedFormGroupId.set(vehicle.vehicleGroupId ?? '');
    this.ensureDriverOptionPresent(
      this.primaryDriverOptions,
      vehicle.primaryDefaultDriverId,
      vehicle.primaryDefaultDriverName,
    );
    this.ensureDriverOptionPresent(
      this.secondaryDriverOptions,
      vehicle.secondaryDefaultDriverId,
      vehicle.secondaryDefaultDriverName,
    );

    this.form.reset({
      vehicleNumber: vehicle.vehicleNumber ?? '',
      name: vehicle.name ?? '',
      foreignName: vehicle.foreignName ?? '',
      vehicleGroupId: vehicle.vehicleGroupId ?? '',
      description: vehicle.description ?? '',
      foreignDescription: vehicle.foreignDescription ?? '',
      model: vehicle.model ?? vehicle.type ?? '',
      odometer: vehicle.odometer ?? 0,
      plateNumber: vehicle.plateNumber ?? '',
      adminNumber: vehicle.adminNumber ?? '',
      manufactureYear: vehicle.manufactureYear || new Date().getFullYear(),
      status: vehicle.status,
      statusDescription: vehicle.statusDescription ?? '',
      foreignStatusDescription: vehicle.foreignStatusDescription ?? '',
      costCenter: vehicle.costCenter ?? '',
      maxCargoWeightKg: vehicle.maxCargoWeightKg ?? 1500,
      licenseExpiry: vehicle.licenseExpiry ? new Date(vehicle.licenseExpiry) : null,
      primaryDefaultDriverId: vehicle.primaryDefaultDriverId ?? null,
      secondaryDefaultDriverId: vehicle.secondaryDefaultDriverId ?? null,
    });
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  private ensureDriverOptionPresent(
    targetSignal: typeof this.primaryDriverOptions,
    id?: string,
    name?: string,
  ): void {
    if (!id || !name) {
      return;
    }
    const current = targetSignal();
    if (!current.some(d => d.id === id)) {
      targetSignal.set([{ id, name, phoneNumber: '', licenseNumber: '' }, ...current]);
    }
  }

  openSeatMapPreview(vehicle: VehicleDto): void {
    this.previewVehicle.set(vehicle);
    this.isSeatMapModalOpen.set(true);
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

    const raw = this.form.getRawValue();
    const payload: CreateUpdateVehicleDto = {
      vehicleNumber: raw.vehicleNumber.trim(),
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      vehicleGroupId: raw.vehicleGroupId,
      description: raw.description?.trim() || undefined,
      foreignDescription: raw.foreignDescription?.trim() || undefined,
      model: raw.model.trim(),
      odometer: Number(raw.odometer ?? 0),
      plateNumber: raw.plateNumber.trim(),
      adminNumber: raw.adminNumber?.trim() || undefined,
      manufactureYear: Number(raw.manufactureYear),
      status: raw.status,
      statusDescription: raw.statusDescription?.trim() || undefined,
      foreignStatusDescription: raw.foreignStatusDescription?.trim() || undefined,
      costCenter: raw.costCenter?.trim() || undefined,
      maxCargoWeightKg: raw.maxCargoWeightKg ?? undefined,
      licenseExpiry: raw.licenseExpiry ? raw.licenseExpiry.toISOString() : undefined,
      primaryDefaultDriverId: raw.primaryDefaultDriverId || undefined,
      secondaryDefaultDriverId: raw.secondaryDefaultDriverId || undefined,
    };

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
