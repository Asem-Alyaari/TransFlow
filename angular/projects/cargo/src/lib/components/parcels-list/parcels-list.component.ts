import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzProgressModule } from 'ng-zorro-antd/progress';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  AvailableTripForCargoDto,
  CargoPaymentMethod,
  PARCEL_CATEGORY_LABELS,
  PARCEL_STATUS_META,
  PAYMENT_METHOD_LABELS,
  PAYMENT_TERM_LABELS,
  ParcelPaymentTerm,
  ParcelShipmentDetailDto,
  ParcelShipmentListDto,
  ParcelStatus,
  StationLookupDto,
} from '../../models/cargo.model';
import { ParcelShipmentService } from '../../services/parcel-shipment.service';

@Component({
  selector: 'lib-parcels-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DatePipe,
    DecimalPipe,
    FormsModule,
    RouterLink,
    LocalizationPipe,
    PermissionDirective,
    NzAlertModule,
    NzButtonModule,
    NzDrawerModule,
    NzEmptyModule,
    NzIconModule,
    NzInputModule,
    NzModalModule,
    NzPopconfirmModule,
    NzProgressModule,
    NzRadioModule,
    NzSelectModule,
    NzSpinModule,
    NzTableModule,
    NzTagModule,
    NzTooltipModule,
  ],
  templateUrl: './parcels-list.component.html',
})
export class ParcelsListComponent implements OnInit {
  private readonly parcelService = inject(ParcelShipmentService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  get drawerPlacement(): 'left' | 'right' {
    return this.localization.currentLang?.startsWith('ar') ? 'left' : 'right';
  }

  readonly parcelStatus = ParcelStatus;
  readonly paymentTermEnum = ParcelPaymentTerm;
  readonly paymentMethodEnum = CargoPaymentMethod;
  readonly statusMeta = PARCEL_STATUS_META;
  readonly categoryLabels = PARCEL_CATEGORY_LABELS;
  readonly paymentTermLabels = PAYMENT_TERM_LABELS;
  readonly paymentMethodLabels = PAYMENT_METHOD_LABELS;

  readonly statusOptions = [
    { value: ParcelStatus.ReceivedAtOrigin, labelKey: 'Cargo::Enum:ParcelStatus.0' },
    { value: ParcelStatus.AssignedToTrip, labelKey: 'Cargo::Enum:ParcelStatus.1' },
    { value: ParcelStatus.InTransit, labelKey: 'Cargo::Enum:ParcelStatus.2' },
    { value: ParcelStatus.ArrivedAtDestination, labelKey: 'Cargo::Enum:ParcelStatus.3' },
    { value: ParcelStatus.Delivered, labelKey: 'Cargo::Enum:ParcelStatus.4' },
    { value: ParcelStatus.Returned, labelKey: 'Cargo::Enum:ParcelStatus.5' },
    { value: ParcelStatus.Damaged, labelKey: 'Cargo::Enum:ParcelStatus.6' },
    { value: ParcelStatus.Lost, labelKey: 'Cargo::Enum:ParcelStatus.7' },
    { value: ParcelStatus.Cancelled, labelKey: 'Cargo::Enum:ParcelStatus.8' },
  ];

  readonly paymentTermOptions = [
    { value: ParcelPaymentTerm.Prepaid, labelKey: 'Cargo::Enum:ParcelPaymentTerm.0' },
    { value: ParcelPaymentTerm.CollectAtDestination, labelKey: 'Cargo::Enum:ParcelPaymentTerm.1' },
  ];

  readonly paymentMethodOptions = [
    { value: CargoPaymentMethod.Cash, labelKey: 'Cargo::Enum:CargoPaymentMethod.0' },
    { value: CargoPaymentMethod.Card, labelKey: 'Cargo::Enum:CargoPaymentMethod.1' },
    { value: CargoPaymentMethod.Wallet, labelKey: 'Cargo::Enum:CargoPaymentMethod.2' },
  ];

  // Table & filters
  readonly stations = signal<StationLookupDto[]>([]);
  readonly parcels = signal<ParcelShipmentListDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly sorting = signal<string | undefined>(undefined);
  readonly filter = signal('');
  readonly selectedStatus = signal<ParcelStatus | undefined>(undefined);
  readonly selectedOriginId = signal<string | undefined>(undefined);
  readonly selectedDestinationId = signal<string | undefined>(undefined);
  readonly selectedPaymentTerm = signal<ParcelPaymentTerm | undefined>(undefined);

  // Details drawer
  readonly isDrawerOpen = signal(false);
  readonly loadingDetail = signal(false);
  readonly selectedDetail = signal<ParcelShipmentDetailDto | null>(null);

  // Assign trip modal
  readonly isAssignModalOpen = signal(false);
  readonly assignTargetParcel = signal<ParcelShipmentListDto | null>(null);
  readonly availableTrips = signal<AvailableTripForCargoDto[]>([]);
  readonly loadingTrips = signal(false);
  readonly selectedTripId = signal<string | null>(null);
  readonly assignNotes = signal('');
  readonly assigning = signal(false);

  // Arrived modal
  readonly isArrivedModalOpen = signal(false);
  readonly arrivedTargetParcel = signal<ParcelShipmentListDto | null>(null);
  readonly arrivedNotes = signal('');
  readonly markingArrived = signal(false);

  // Deliver POD modal
  readonly isDeliverModalOpen = signal(false);
  readonly deliverTargetParcel = signal<ParcelShipmentListDto | null>(null);
  readonly receivedByName = signal('');
  readonly receivedByIdNumber = signal('');
  readonly deliveryOtp = signal('');
  readonly deliverPaymentMethod = signal<CargoPaymentMethod | null>(CargoPaymentMethod.Cash);
  readonly deliveryNotes = signal('');
  readonly delivering = signal(false);

  // Report exception modal
  readonly isExceptionModalOpen = signal(false);
  readonly exceptionTargetParcel = signal<ParcelShipmentListDto | null>(null);
  readonly exceptionStatus = signal<ParcelStatus>(ParcelStatus.Damaged);
  readonly exceptionNotes = signal('');
  readonly reportingException = signal(false);

  ngOnInit(): void {
    this.loadStations();
    this.loadParcels();
  }

  loadStations(): void {
    this.parcelService.getStationsLookup().subscribe(items => {
      this.stations.set(items ?? []);
      this.cdr.markForCheck();
    });
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    this.sorting.set(
      activeSort
        ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
        : undefined,
    );
    this.loadParcels();
  }

  onFilterChanged(): void {
    this.pageIndex.set(1);
    this.loadParcels();
  }

  loadParcels(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.parcelService
      .getList({
        filter: this.filter().trim() || undefined,
        status: this.selectedStatus(),
        originStationId: this.selectedOriginId(),
        destinationStationId: this.selectedDestinationId(),
        paymentTerm: this.selectedPaymentTerm(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.parcels.set(res.items ?? []);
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

  openDetails(item: ParcelShipmentListDto): void {
    this.isDrawerOpen.set(true);
    this.loadingDetail.set(true);
    this.selectedDetail.set(null);
    this.cdr.markForCheck();

    this.parcelService.get(item.id).subscribe({
      next: detail => {
        this.selectedDetail.set(detail);
        this.loadingDetail.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingDetail.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  openAssignModal(item: ParcelShipmentListDto): void {
    this.assignTargetParcel.set(item);
    this.selectedTripId.set(null);
    this.assignNotes.set('');
    this.availableTrips.set([]);
    this.isAssignModalOpen.set(true);
    this.loadingTrips.set(true);
    this.cdr.markForCheck();

    this.parcelService.getAvailableTrips(item.id).subscribe({
      next: trips => {
        this.availableTrips.set(trips ?? []);
        const firstEligible = (trips ?? []).find(
          t => t.remainingCargoWeightKg >= item.actualWeightKg,
        );
        if (firstEligible) {
          this.selectedTripId.set(firstEligible.tripId);
        }
        this.loadingTrips.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingTrips.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  confirmAssign(): void {
    const parcel = this.assignTargetParcel();
    const tripId = this.selectedTripId();
    if (!parcel || !tripId) return;

    this.assigning.set(true);
    this.parcelService
      .assignToTrip(parcel.id, {
        tripId,
        notes: this.assignNotes().trim() || undefined,
      })
      .subscribe({
        next: () => {
          this.assigning.set(false);
          this.isAssignModalOpen.set(false);
          this.message.success(this.localization.instant('Cargo::Parcels:AssignSuccess'));
          this.loadParcels();
        },
        error: () => {
          this.assigning.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  unassignTrip(item: ParcelShipmentListDto): void {
    this.parcelService.unassignFromTrip(item.id).subscribe(() => {
      this.message.success(this.localization.instant('Cargo::Parcels:UnassignSuccess'));
      this.loadParcels();
    });
  }

  markInTransit(item: ParcelShipmentListDto): void {
    this.parcelService.markInTransit(item.id).subscribe(() => {
      this.message.success(this.localization.instant('Cargo::Parcels:InTransitSuccess'));
      this.loadParcels();
    });
  }

  openArrivedModal(item: ParcelShipmentListDto): void {
    this.arrivedTargetParcel.set(item);
    this.arrivedNotes.set('');
    this.isArrivedModalOpen.set(true);
  }

  confirmArrived(): void {
    const parcel = this.arrivedTargetParcel();
    if (!parcel) return;

    this.markingArrived.set(true);
    this.parcelService
      .markArrived(parcel.id, { notes: this.arrivedNotes().trim() || undefined })
      .subscribe({
        next: () => {
          this.markingArrived.set(false);
          this.isArrivedModalOpen.set(false);
          this.message.success(this.localization.instant('Cargo::Parcels:ArrivedSuccess'));
          this.loadParcels();
        },
        error: () => {
          this.markingArrived.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openDeliverModal(item: ParcelShipmentListDto): void {
    this.deliverTargetParcel.set(item);
    this.receivedByName.set(item.receiverName);
    this.receivedByIdNumber.set('');
    this.deliveryOtp.set('');
    this.deliverPaymentMethod.set(CargoPaymentMethod.Cash);
    this.deliveryNotes.set('');
    this.isDeliverModalOpen.set(true);
  }

  confirmDeliver(): void {
    const parcel = this.deliverTargetParcel();
    if (!parcel) return;

    if (!this.receivedByName().trim() || !this.receivedByIdNumber().trim()) {
      this.message.warning(this.localization.instant('Cargo::Cargo:Parcel:0012'));
      return;
    }

    const needsCollectPayment =
      parcel.paymentTerm === ParcelPaymentTerm.CollectAtDestination && !parcel.isPaid;

    if (needsCollectPayment && this.deliverPaymentMethod() === null) {
      this.message.warning(this.localization.instant('Cargo::Cargo:Parcel:0008'));
      return;
    }

    this.delivering.set(true);
    this.parcelService
      .deliver(parcel.id, {
        receivedByName: this.receivedByName().trim(),
        receivedByIdNumber: this.receivedByIdNumber().trim(),
        deliveryOtp: this.deliveryOtp().trim() || undefined,
        paymentMethod: needsCollectPayment ? this.deliverPaymentMethod() : null,
        deliveryNotes: this.deliveryNotes().trim() || undefined,
      })
      .subscribe({
        next: () => {
          this.delivering.set(false);
          this.isDeliverModalOpen.set(false);
          this.message.success(this.localization.instant('Cargo::Parcels:DeliverSuccess'));
          this.loadParcels();
        },
        error: () => {
          this.delivering.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openExceptionModal(item: ParcelShipmentListDto): void {
    this.exceptionTargetParcel.set(item);
    this.exceptionStatus.set(
      item.status === ParcelStatus.ArrivedAtDestination
        ? ParcelStatus.Returned
        : ParcelStatus.Damaged,
    );
    this.exceptionNotes.set('');
    this.isExceptionModalOpen.set(true);
  }

  getExceptionStatusOptions(item: ParcelShipmentListDto | null) {
    if (!item) return [];
    const options = [
      { value: ParcelStatus.Damaged, labelKey: 'Cargo::Enum:ParcelStatus.6' },
      { value: ParcelStatus.Lost, labelKey: 'Cargo::Enum:ParcelStatus.7' },
    ];
    if (item.status === ParcelStatus.ArrivedAtDestination) {
      options.unshift({ value: ParcelStatus.Returned, labelKey: 'Cargo::Enum:ParcelStatus.5' });
    }
    return options;
  }

  confirmException(): void {
    const parcel = this.exceptionTargetParcel();
    if (!parcel || !this.exceptionNotes().trim()) {
      this.message.warning(this.localization.instant('Cargo::Cargo:Parcel:0013'));
      return;
    }

    this.reportingException.set(true);
    this.parcelService
      .reportException(parcel.id, {
        targetStatus: this.exceptionStatus(),
        notes: this.exceptionNotes().trim(),
      })
      .subscribe({
        next: () => {
          this.reportingException.set(false);
          this.isExceptionModalOpen.set(false);
          this.message.success(this.localization.instant('Cargo::Parcels:ExceptionSuccess'));
          this.loadParcels();
        },
        error: () => {
          this.reportingException.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  cancelParcel(item: ParcelShipmentListDto): void {
    this.parcelService.cancel(item.id, {}).subscribe(() => {
      this.message.success(this.localization.instant('Cargo::Parcels:CancelSuccess'));
      this.loadParcels();
    });
  }

  getTripUsedPercent(trip: AvailableTripForCargoDto): number {
    if (!trip.maxCargoWeightKg || trip.maxCargoWeightKg <= 0) return 0;
    return Math.min(100, Math.round((trip.bookedCargoWeightKg / trip.maxCargoWeightKg) * 100));
  }
}
