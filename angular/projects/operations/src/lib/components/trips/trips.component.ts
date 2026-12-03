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
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  BulkGenerateTripsDto,
  CreateTripDto,
  FareClass,
  FleetDriverLookupDto,
  FleetVehicleLookupDto,
  RouteLookupDto,
  TripDto,
  TripStatus,
} from '../../models/operations.model';
import { RouteService } from '../../services/route.service';
import { TripService } from '../../services/trip.service';

@Component({
  selector: 'lib-trips',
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
  ],
  templateUrl: './trips.component.html',
})
export class TripsComponent implements OnInit {
  private readonly tripService = inject(TripService);
  private readonly routeService = inject(RouteService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly tripStatus = TripStatus;
  readonly fareClassOptions = [
    { value: FareClass.Standard, labelKey: 'Operations::Enum:FareClass.0' },
    { value: FareClass.FirstClass, labelKey: 'Operations::Enum:FareClass.1' },
    { value: FareClass.Vip, labelKey: 'Operations::Enum:FareClass.2' },
  ];

  // Signals
  readonly trips = signal<TripDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly tripDateFilter = signal<string>('');
  readonly selectedRouteFilter = signal<string | undefined>(undefined);
  readonly selectedStatusFilter = signal<TripStatus | undefined>(undefined);

  readonly routesLookup = signal<RouteLookupDto[]>([]);
  readonly vehiclesLookup = signal<FleetVehicleLookupDto[]>([]);
  readonly driversLookup = signal<FleetDriverLookupDto[]>([]);

  readonly isCreateModalOpen = signal(false);
  readonly isBulkModalOpen = signal(false);
  readonly isSaving = signal(false);

  private readonly todayStr = new Date().toISOString().slice(0, 10);

  createForm = this.fb.nonNullable.group({
    routeId: ['', [Validators.required]],
    tripDate: [this.todayStr, [Validators.required]],
    departureTime: ['08:00', [Validators.required]],
    fareClass: [FareClass.Standard, [Validators.required]],
    vehicleId: [null as string | null],
    driverId: [null as string | null],
  });

  bulkForm = this.fb.nonNullable.group({
    routeId: ['', [Validators.required]],
    startDate: [this.todayStr, [Validators.required]],
    endDate: [this.todayStr, [Validators.required]],
    departureTimes: ['08:00, 12:00, 16:00, 20:00', [Validators.required]],
    fareClass: [FareClass.Standard, [Validators.required]],
    vehicleId: [null as string | null],
    driverId: [null as string | null],
  });

  ngOnInit(): void {
    this.loadTrips();
    this.loadLookups();
  }

  loadLookups(): void {
    this.routeService.getLookup().subscribe(items => {
      this.routesLookup.set(items ?? []);
      this.cdr.markForCheck();
    });
    this.tripService.getActiveVehiclesLookup().subscribe(items => {
      this.vehiclesLookup.set(items ?? []);
      this.cdr.markForCheck();
    });
    this.tripService.getActiveDriversLookup().subscribe(items => {
      this.driversLookup.set(items ?? []);
      this.cdr.markForCheck();
    });
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    this.loadTrips();
  }

  onDateFilterChange(value: string): void {
    this.tripDateFilter.set(value);
    this.pageIndex.set(1);
    this.loadTrips();
  }

  onRouteFilterChange(routeId: string | undefined): void {
    this.selectedRouteFilter.set(routeId);
    this.pageIndex.set(1);
    this.loadTrips();
  }

  onStatusFilterChange(status: TripStatus | undefined): void {
    this.selectedStatusFilter.set(status);
    this.pageIndex.set(1);
    this.loadTrips();
  }

  clearDateFilter(): void {
    this.tripDateFilter.set('');
    this.pageIndex.set(1);
    this.loadTrips();
  }

  loadTrips(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.tripService
      .getList({
        tripDate: this.tripDateFilter() || undefined,
        routeId: this.selectedRouteFilter(),
        status: this.selectedStatusFilter(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.trips.set(res.items ?? []);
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
    this.createForm.reset({
      routeId: this.routesLookup()[0]?.id ?? '',
      tripDate: this.todayStr,
      departureTime: '08:00',
      fareClass: FareClass.Standard,
      vehicleId: null,
      driverId: null,
    });
    this.isCreateModalOpen.set(true);
    this.cdr.markForCheck();
  }

  openBulkModal(): void {
    this.bulkForm.reset({
      routeId: this.routesLookup()[0]?.id ?? '',
      startDate: this.todayStr,
      endDate: this.todayStr,
      departureTimes: '08:00, 12:00, 16:00, 20:00',
      fareClass: FareClass.Standard,
      vehicleId: null,
      driverId: null,
    });
    this.isBulkModalOpen.set(true);
    this.cdr.markForCheck();
  }

  saveCreate(): void {
    if (this.createForm.invalid) {
      Object.values(this.createForm.controls).forEach(c => {
        c.markAsDirty();
        c.updateValueAndValidity();
      });
      return;
    }

    const raw = this.createForm.getRawValue();
    const payload: CreateTripDto = {
      routeId: raw.routeId,
      tripDate: raw.tripDate,
      departureTime: raw.departureTime,
      fareClass: raw.fareClass,
      vehicleId: raw.vehicleId || undefined,
      driverId: raw.driverId || undefined,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.tripService.create(payload).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.isCreateModalOpen.set(false);
        this.message.success(this.localization.instant('Operations::Trips:CreatedSuccess'));
        this.loadTrips();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  saveBulk(): void {
    if (this.bulkForm.invalid) {
      Object.values(this.bulkForm.controls).forEach(c => {
        c.markAsDirty();
        c.updateValueAndValidity();
      });
      return;
    }

    const raw = this.bulkForm.getRawValue();
    const payload: BulkGenerateTripsDto = {
      routeId: raw.routeId,
      startDate: raw.startDate,
      endDate: raw.endDate,
      departureTimes: raw.departureTimes,
      fareClass: raw.fareClass,
      vehicleId: raw.vehicleId || undefined,
      driverId: raw.driverId || undefined,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.tripService.bulkGenerate(payload).subscribe({
      next: created => {
        this.isSaving.set(false);
        this.isBulkModalOpen.set(false);
        this.message.success(
          this.localization.instant('Operations::Trips:BulkSuccess', String(created.length)),
        );
        this.loadTrips();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  startTrip(trip: TripDto): void {
    this.tripService.start(trip.id).subscribe(() => {
      this.message.success(this.localization.instant('Operations::Trips:StartedSuccess'));
      this.loadTrips();
    });
  }

  completeTrip(trip: TripDto): void {
    this.tripService.complete(trip.id).subscribe(() => {
      this.message.success(this.localization.instant('Operations::Trips:CompletedSuccess'));
      this.loadTrips();
    });
  }

  cancelTrip(trip: TripDto): void {
    this.tripService.cancel(trip.id).subscribe(() => {
      this.message.success(this.localization.instant('Operations::Trips:CancelledSuccess'));
      this.loadTrips();
    });
  }

  getStatusMeta(status: TripStatus): { labelKey: string; color: string } {
    switch (status) {
      case TripStatus.Scheduled:
        return { labelKey: 'Operations::Enum:TripStatus.0', color: 'orange' };
      case TripStatus.Running:
        return { labelKey: 'Operations::Enum:TripStatus.1', color: 'blue' };
      case TripStatus.Completed:
        return { labelKey: 'Operations::Enum:TripStatus.2', color: 'green' };
      case TripStatus.Cancelled:
        return { labelKey: 'Operations::Enum:TripStatus.3', color: 'red' };
    }
  }
}
