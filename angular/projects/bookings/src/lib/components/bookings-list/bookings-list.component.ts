import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { RefundPolicyTimelineComponent } from '@trans-flow/pricing';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  BOOKING_STATUS_META,
  BookingDetailDto,
  BookingLegType,
  BookingListDto,
  BookingModificationOptionsDto,
  BookingStatus,
  CancellationPreviewDto,
  FARE_CLASS_LABELS,
  PAYMENT_METHOD_LABELS,
  TripBookingType,
} from '../../models/bookings.model';
import { BookingService } from '../../services/booking.service';
import { SeatMapComponent } from '../shared/seat-map.component';

@Component({
  selector: 'lib-bookings-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DatePipe,
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzDrawerModule,
    NzInputModule,
    NzSelectModule,
    NzIconModule,
    NzTooltipModule,
    NzSpinModule,
    NzAlertModule,
    RefundPolicyTimelineComponent,
    SeatMapComponent,
  ],
  templateUrl: './bookings-list.component.html',
})
export class BookingsListComponent implements OnInit {
  private readonly bookingService = inject(BookingService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  get drawerPlacement(): 'left' | 'right' {
    return this.localization.currentLang?.startsWith('ar') ? 'left' : 'right';
  }

  readonly bookingStatus = BookingStatus;
  readonly bookingLegType = BookingLegType;
  readonly tripBookingType = TripBookingType;
  readonly statusMeta = BOOKING_STATUS_META;
  readonly fareClassLabels = FARE_CLASS_LABELS;
  readonly paymentMethodLabels = PAYMENT_METHOD_LABELS;

  readonly statusOptions = [
    { value: BookingStatus.Pending, labelKey: 'Bookings::Enum:BookingStatus.0' },
    { value: BookingStatus.Confirmed, labelKey: 'Bookings::Enum:BookingStatus.1' },
    { value: BookingStatus.CheckedIn, labelKey: 'Bookings::Enum:BookingStatus.2' },
    { value: BookingStatus.Cancelled, labelKey: 'Bookings::Enum:BookingStatus.3' },
    { value: BookingStatus.NoShow, labelKey: 'Bookings::Enum:BookingStatus.4' },
    { value: BookingStatus.Completed, labelKey: 'Bookings::Enum:BookingStatus.5' },
    { value: BookingStatus.Refunded, labelKey: 'Bookings::Enum:BookingStatus.6' },
  ];

  // Table state
  readonly bookings = signal<BookingListDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly sorting = signal<string | undefined>(undefined);
  readonly filter = signal('');
  readonly selectedStatus = signal<BookingStatus | undefined>(undefined);

  // Details Drawer
  readonly isDrawerOpen = signal(false);
  readonly loadingDetail = signal(false);
  readonly selectedDetail = signal<BookingDetailDto | null>(null);

  // Cancel / Refund Modal
  readonly isCancelModalOpen = signal(false);
  readonly loadingCancelPreview = signal(false);
  readonly cancelling = signal(false);
  readonly cancelPreview = signal<CancellationPreviewDto | null>(null);
  readonly cancelReason = signal('');

  // Modify Modal
  readonly isModifyModalOpen = signal(false);
  readonly loadingModOptions = signal(false);
  readonly modifying = signal(false);
  readonly modOptions = signal<BookingModificationOptionsDto | null>(null);
  readonly modifyTargetTripId = signal<string | null>(null);
  readonly modifySelectedSeats = signal<string[]>([]);

  readonly activeModifyTrip = computed(() => {
    const opts = this.modOptions();
    if (!opts) return null;
    const tripId = this.modifyTargetTripId() ?? opts.currentOutboundTripId;
    const alt = opts.alternativeTrips.find(t => t.tripId === tripId);
    if (alt) return alt;
    return {
      tripId: opts.currentOutboundTripId,
      tripCode: '',
      routeName: '',
      tripDate: '',
      departureTime: '',
      arrivalTime: '',
      fareClass: 0,
      totalSeats: opts.currentTotalSeats,
      availableSeatsCount: opts.currentAvailableSeats.length,
      seatLayout: opts.currentSeatLayout,
      seatLayoutJson: opts.currentSeatLayoutJson,
      effectiveSeatPrice: 0,
      occupiedSeatNumbers: opts.currentOccupiedSeats,
      availableSeatNumbers: opts.currentAvailableSeats,
    };
  });

  readonly hasCurrentTripInAlternatives = computed(() => {
    const opts = this.modOptions();
    if (!opts) return false;
    return opts.alternativeTrips.some(t => t.tripId === opts.currentOutboundTripId);
  });

  ngOnInit(): void {
    this.loadBookings();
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
    this.loadBookings();
  }

  onSearchChange(val: string): void {
    this.filter.set(val);
    this.pageIndex.set(1);
    this.loadBookings();
  }

  onStatusFilterChange(status: BookingStatus | undefined): void {
    this.selectedStatus.set(status ?? undefined);
    this.pageIndex.set(1);
    this.loadBookings();
  }

  loadBookings(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.bookingService
      .getList({
        filter: this.filter().trim() || undefined,
        status: this.selectedStatus(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.bookings.set(res.items ?? []);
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

  canCancelOrModify(booking: BookingListDto): boolean {
    return booking.status === BookingStatus.Confirmed || booking.status === BookingStatus.Pending;
  }

  openDetailDrawer(booking: BookingListDto): void {
    this.isDrawerOpen.set(true);
    this.loadingDetail.set(true);
    this.selectedDetail.set(null);
    this.cdr.markForCheck();

    this.bookingService.get(booking.id).subscribe({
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

  closeDetailDrawer(): void {
    this.isDrawerOpen.set(false);
  }

  openCancelModal(booking: BookingListDto): void {
    this.isCancelModalOpen.set(true);
    this.loadingCancelPreview.set(true);
    this.cancelPreview.set(null);
    this.cancelReason.set('');
    this.cdr.markForCheck();

    this.bookingService.previewCancellation(booking.id).subscribe({
      next: preview => {
        this.cancelPreview.set(preview);
        this.loadingCancelPreview.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingCancelPreview.set(false);
        this.isCancelModalOpen.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  confirmCancel(): void {
    const preview = this.cancelPreview();
    if (!preview) return;

    this.cancelling.set(true);
    this.cdr.markForCheck();

    this.bookingService
      .cancel(preview.bookingId, {
        reason: this.cancelReason().trim() || undefined,
      })
      .subscribe({
        next: updated => {
          this.cancelling.set(false);
          this.isCancelModalOpen.set(false);
          this.message.success(
            updated.refundAmount && updated.refundAmount > 0
              ? this.localization.instant(
                  'Bookings::Bookings:CancelRefundSuccess',
                  updated.pnr,
                  String(updated.refundAmount),
                )
              : this.localization.instant('Bookings::Bookings:CancelSuccess', updated.pnr),
          );
          this.loadBookings();
          if (this.selectedDetail()?.id === updated.id) {
            this.selectedDetail.set(updated);
          }
          this.cdr.markForCheck();
        },
        error: () => {
          this.cancelling.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openModifyModal(booking: BookingListDto): void {
    this.isModifyModalOpen.set(true);
    this.loadingModOptions.set(true);
    this.modOptions.set(null);
    this.cdr.markForCheck();

    this.bookingService.getModificationOptions(booking.id).subscribe({
      next: opts => {
        this.modOptions.set(opts);
        this.modifyTargetTripId.set(opts.currentOutboundTripId);
        this.modifySelectedSeats.set([...(opts.currentOutboundSeats ?? [])]);
        this.loadingModOptions.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingModOptions.set(false);
        this.isModifyModalOpen.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onModifyTripChange(tripId: string): void {
    const opts = this.modOptions();
    this.modifyTargetTripId.set(tripId);
    if (!opts) return;

    if (tripId === opts.currentOutboundTripId) {
      this.modifySelectedSeats.set([...opts.currentOutboundSeats]);
    } else {
      const target = opts.alternativeTrips.find(t => t.tripId === tripId);
      const requiredCount = opts.currentOutboundSeats.length;
      const autoSeats = (target?.availableSeatNumbers ?? []).slice(0, requiredCount);
      this.modifySelectedSeats.set(autoSeats);
    }
  }

  onModifySeatsChange(seats: string[]): void {
    this.modifySelectedSeats.set([...seats].sort());
  }

  saveModification(): void {
    const opts = this.modOptions();
    if (!opts || !opts.isAllowed) return;

    const requiredCount = opts.currentOutboundSeats.length;
    const selected = this.modifySelectedSeats();
    if (selected.length !== requiredCount) {
      this.message.warning(
        this.localization.instant('Bookings::Bookings:ExactSeatsWarning', String(requiredCount)),
      );
      return;
    }

    this.modifying.set(true);
    this.cdr.markForCheck();

    this.bookingService
      .modify(opts.bookingId, {
        targetTripId: this.modifyTargetTripId() ?? undefined,
        newSeats: selected,
      })
      .subscribe({
        next: updated => {
          this.modifying.set(false);
          this.isModifyModalOpen.set(false);
          this.message.success(
            this.localization.instant('Bookings::Bookings:ModifySuccess', updated.pnr),
          );
          this.loadBookings();
          if (this.selectedDetail()?.id === updated.id) {
            this.selectedDetail.set(updated);
          }
          this.cdr.markForCheck();
        },
        error: () => {
          this.modifying.set(false);
          this.cdr.markForCheck();
        },
      });
  }
}
