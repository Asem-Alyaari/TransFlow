import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStepsModule } from 'ng-zorro-antd/steps';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  BookingDetailDto,
  BookingLegType,
  FARE_CLASS_LABELS,
  PAYMENT_METHOD_LABELS,
  PaymentMethod,
  PosPassengerInputDto,
  PosPricePreviewDto,
  PosSeatMapDto,
  PosTripSearchResultDto,
  StationLookupDto,
  TripBookingType,
} from '../../models/bookings.model';
import { PosService } from '../../services/pos.service';
import { SeatMapComponent } from '../shared/seat-map.component';

type PosStage =
  | 'search'
  | 'outbound-seats'
  | 'return-search'
  | 'return-seats'
  | 'payment'
  | 'ticket';

@Component({
  selector: 'lib-pos',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzStepsModule,
    NzRadioModule,
    NzSelectModule,
    NzButtonModule,
    NzInputModule,
    NzTagModule,
    NzSpinModule,
    NzIconModule,
    NzAlertModule,
    NzEmptyModule,
    SeatMapComponent,
  ],
  templateUrl: './pos.component.html',
  styles: [
    `
      @media print {
        .no-print {
          display: none !important;
        }
        .print-ticket-sheet {
          border: 1px solid #cbd5e1 !important;
          box-shadow: none !important;
          margin: 0 !important;
          padding: 16px !important;
        }
      }
    `,
  ],
})
export class PosComponent implements OnInit {
  private readonly posService = inject(PosService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  get isRtl(): boolean {
    return this.localization.currentLang?.startsWith('ar') ?? true;
  }

  get forwardArrowIcon(): string {
    return this.isRtl ? 'arrow-left' : 'arrow-right';
  }

  get backArrowIcon(): string {
    return this.isRtl ? 'arrow-right' : 'arrow-left';
  }

  readonly tripBookingType = TripBookingType;
  readonly paymentMethodEnum = PaymentMethod;
  readonly bookingLegType = BookingLegType;
  readonly fareClassLabels = FARE_CLASS_LABELS;
  readonly paymentMethodLabels = PAYMENT_METHOD_LABELS;

  private readonly todayStr = this.formatDateOffset(0);
  private readonly tomorrowStr = this.formatDateOffset(1);

  // Stage & Wizard Steps
  readonly stage = signal<PosStage>('search');
  readonly tripType = signal<TripBookingType>(TripBookingType.OneWay);

  readonly stepsList = computed(() => {
    if (this.tripType() === TripBookingType.RoundTrip) {
      return [
        { key: 'search' as PosStage, titleKey: 'Bookings::Pos:StepSearch' },
        { key: 'outbound-seats' as PosStage, titleKey: 'Bookings::Pos:StepOutboundSeats' },
        { key: 'return-search' as PosStage, titleKey: 'Bookings::Pos:StepReturnSearch' },
        { key: 'return-seats' as PosStage, titleKey: 'Bookings::Pos:StepReturnSeats' },
        { key: 'payment' as PosStage, titleKey: 'Bookings::Pos:StepPayment' },
        { key: 'ticket' as PosStage, titleKey: 'Bookings::Pos:StepTicket' },
      ];
    }
    return [
      { key: 'search' as PosStage, titleKey: 'Bookings::Pos:StepSearch' },
      { key: 'outbound-seats' as PosStage, titleKey: 'Bookings::Pos:StepOutboundSeats' },
      { key: 'payment' as PosStage, titleKey: 'Bookings::Pos:StepPayment' },
      { key: 'ticket' as PosStage, titleKey: 'Bookings::Pos:StepTicket' },
    ];
  });

  readonly currentStepIndex = computed(() => {
    const idx = this.stepsList().findIndex(s => s.key === this.stage());
    return idx >= 0 ? idx : 0;
  });

  // Lookups & Stage 1 Search
  readonly stations = signal<StationLookupDto[]>([]);
  readonly fromStationId = signal<string | null>(null);
  readonly toStationId = signal<string | null>(null);
  readonly outboundDate = signal<string>(this.todayStr);
  readonly returnDate = signal<string>(this.tomorrowStr);

  readonly searchingOutbound = signal(false);
  readonly outboundSearched = signal(false);
  readonly outboundTrips = signal<PosTripSearchResultDto[]>([]);
  readonly selectedOutboundTrip = signal<PosTripSearchResultDto | null>(null);

  // Stage 2 Outbound Seats & Passengers
  readonly loadingOutboundSeatMap = signal(false);
  readonly outboundSeatMap = signal<PosSeatMapDto | null>(null);
  readonly selectedOutboundSeats = signal<string[]>([]);
  readonly bookerPhone = signal<string>('');
  readonly outboundPassengers = signal<PosPassengerInputDto[]>([]);

  readonly outboundLiveTotal = computed(() => {
    const unit = this.outboundSeatMap()?.unitSeatPrice ?? 0;
    return Number((unit * this.selectedOutboundSeats().length).toFixed(2));
  });

  // Stage 3 Return Search
  readonly searchingReturn = signal(false);
  readonly returnSearched = signal(false);
  readonly returnTrips = signal<PosTripSearchResultDto[]>([]);
  readonly selectedReturnTrip = signal<PosTripSearchResultDto | null>(null);

  // Stage 4 Return Seats & Passengers
  readonly loadingReturnSeatMap = signal(false);
  readonly returnSeatMap = signal<PosSeatMapDto | null>(null);
  readonly selectedReturnSeats = signal<string[]>([]);
  readonly returnPassengers = signal<PosPassengerInputDto[]>([]);

  readonly returnLiveTotal = computed(() => {
    const unit = this.returnSeatMap()?.unitSeatPrice ?? 0;
    return Number((unit * this.selectedReturnSeats().length).toFixed(2));
  });

  // Stage 5 Payment
  readonly loadingPreview = signal(false);
  readonly pricePreview = signal<PosPricePreviewDto | null>(null);
  readonly paymentMethod = signal<PaymentMethod>(PaymentMethod.Cash);
  // Client-side only card fields — never sent to backend except last 4 digits
  readonly cardNumber = signal<string>('');
  readonly cardExpiry = signal<string>('');
  readonly cardCvv = signal<string>('');
  readonly issuing = signal(false);

  // Stage 6 Issued Ticket
  readonly issuedBooking = signal<BookingDetailDto | null>(null);

  ngOnInit(): void {
    this.loadStations();
  }

  private loadStations(): void {
    this.posService.getStationsLookup().subscribe({
      next: list => {
        this.stations.set(list ?? []);
        if ((list ?? []).length >= 2 && !this.fromStationId() && !this.toStationId()) {
          const cairo = list.find(s => s.code.startsWith('CAI')) ?? list[0];
          const alex = list.find(s => s.code.startsWith('ALX')) ?? list[1];
          this.fromStationId.set(cairo.id);
          this.toStationId.set(alex.id);
        }
        this.cdr.markForCheck();
      },
    });
  }

  onTripTypeChange(type: TripBookingType): void {
    this.tripType.set(type);
    if (type === TripBookingType.OneWay) {
      this.selectedReturnTrip.set(null);
      this.returnSeatMap.set(null);
      this.selectedReturnSeats.set([]);
      this.returnPassengers.set([]);
    }
  }

  swapStations(): void {
    const from = this.fromStationId();
    const to = this.toStationId();
    this.fromStationId.set(to);
    this.toStationId.set(from);
    this.outboundTrips.set([]);
    this.selectedOutboundTrip.set(null);
    this.outboundSearched.set(false);
  }

  searchOutboundTrips(): void {
    const fromId = this.fromStationId();
    const toId = this.toStationId();
    const date = this.outboundDate();

    if (!fromId || !toId) {
      this.message.warning(this.localization.instant('Bookings::Pos:SelectStationsWarning'));
      return;
    }
    if (fromId === toId) {
      this.message.warning(this.localization.instant('Bookings::Pos:SameStationsWarning'));
      return;
    }
    if (!date) {
      this.message.warning(this.localization.instant('Bookings::Pos:SelectOutboundDateWarning'));
      return;
    }

    this.searchingOutbound.set(true);
    this.selectedOutboundTrip.set(null);
    this.cdr.markForCheck();

    this.posService
      .searchTrips({
        fromStationId: fromId,
        toStationId: toId,
        date,
        requiredSeats: 1,
      })
      .subscribe({
        next: trips => {
          this.outboundTrips.set(trips ?? []);
          this.outboundSearched.set(true);
          this.searchingOutbound.set(false);
          if ((trips ?? []).length === 1) {
            this.selectedOutboundTrip.set(trips[0]);
          }
          this.cdr.markForCheck();
        },
        error: () => {
          this.searchingOutbound.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  selectOutboundTrip(trip: PosTripSearchResultDto): void {
    this.selectedOutboundTrip.set(trip);
  }

  proceedToOutboundSeats(): void {
    const trip = this.selectedOutboundTrip();
    if (!trip) return;

    this.stage.set('outbound-seats');
    this.loadingOutboundSeatMap.set(true);
    this.selectedOutboundSeats.set([]);
    this.outboundPassengers.set([]);
    this.cdr.markForCheck();

    this.posService.getSeatMap(trip.tripId, trip.fromStationId, trip.toStationId).subscribe({
      next: map => {
        this.outboundSeatMap.set(map);
        this.loadingOutboundSeatMap.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingOutboundSeatMap.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onOutboundSeatsChange(seats: string[]): void {
    const sorted = [...seats].sort();
    this.selectedOutboundSeats.set(sorted);

    const existingBySeat = new Map(
      this.outboundPassengers().map(p => [p.seatNumber.toUpperCase(), p]),
    );
    const updated = sorted.map(seat => {
      const existing = existingBySeat.get(seat.toUpperCase());
      return (
        existing ?? {
          passengerName: '',
          idNumber: '',
          phone: '',
          seatNumber: seat,
        }
      );
    });
    this.outboundPassengers.set(updated);
  }

  fillAllOutboundLikeFirst(): void {
    const rows = this.outboundPassengers();
    if (rows.length <= 1) return;
    const first = rows[0];
    this.outboundPassengers.set(
      rows.map((row, idx) =>
        idx === 0
          ? row
          : {
              ...row,
              passengerName: first.passengerName,
              idNumber: first.idNumber,
              phone: first.phone || this.bookerPhone(),
            },
      ),
    );
    this.message.info(this.localization.instant('Bookings::Pos:FilledOutboundLikeFirst'));
  }

  updateOutboundPassenger(index: number, field: keyof PosPassengerInputDto, value: string): void {
    this.outboundPassengers.update(list =>
      list.map((item, i) => (i === index ? { ...item, [field]: value } : item)),
    );
  }

  continueFromOutboundSeats(): void {
    if (!this.validatePassengerSection(this.bookerPhone(), this.outboundPassengers())) {
      return;
    }

    if (this.tripType() === TripBookingType.RoundTrip) {
      this.stage.set('return-search');
      if (!this.returnDate() || this.returnDate() < this.outboundDate()) {
        this.returnDate.set(this.outboundDate());
      }
      this.searchReturnTrips();
    } else {
      this.enterPaymentStage();
    }
  }

  searchReturnTrips(): void {
    const fromId = this.toStationId();
    const toId = this.fromStationId();
    const date = this.returnDate();
    if (!fromId || !toId || !date) return;

    this.searchingReturn.set(true);
    this.selectedReturnTrip.set(null);
    this.cdr.markForCheck();

    const outbound = this.selectedOutboundTrip();

    this.posService
      .searchTrips({
        fromStationId: fromId,
        toStationId: toId,
        date,
        requiredSeats: 1,
      })
      .subscribe({
        next: trips => {
          const filtered = (trips ?? []).filter(t => {
            if (!outbound) return true;
            if (t.tripDate > outbound.tripDate) return true;
            if (t.tripDate === outbound.tripDate) {
              return t.departureTime > outbound.departureTime;
            }
            return false;
          });
          this.returnTrips.set(filtered);
          this.returnSearched.set(true);
          this.searchingReturn.set(false);
          if (filtered.length === 1) {
            this.selectedReturnTrip.set(filtered[0]);
          }
          this.cdr.markForCheck();
        },
        error: () => {
          this.searchingReturn.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  selectReturnTrip(trip: PosTripSearchResultDto): void {
    this.selectedReturnTrip.set(trip);
  }

  proceedToReturnSeats(): void {
    const trip = this.selectedReturnTrip();
    if (!trip) return;

    this.stage.set('return-seats');
    this.loadingReturnSeatMap.set(true);
    this.selectedReturnSeats.set([]);
    this.returnPassengers.set([]);
    this.cdr.markForCheck();

    this.posService.getSeatMap(trip.tripId, trip.fromStationId, trip.toStationId).subscribe({
      next: map => {
        this.returnSeatMap.set(map);
        this.loadingReturnSeatMap.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingReturnSeatMap.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onReturnSeatsChange(seats: string[]): void {
    const sorted = [...seats].sort();
    this.selectedReturnSeats.set(sorted);

    const existingBySeat = new Map(
      this.returnPassengers().map(p => [p.seatNumber.toUpperCase(), p]),
    );
    const outList = this.outboundPassengers();
    const updated = sorted.map((seat, idx) => {
      const existing = existingBySeat.get(seat.toUpperCase());
      if (existing) return existing;
      const outMatch = outList[idx];
      return {
        passengerName: outMatch?.passengerName ?? '',
        idNumber: outMatch?.idNumber ?? '',
        phone: outMatch?.phone ?? '',
        seatNumber: seat,
      };
    });
    this.returnPassengers.set(updated);
  }

  fillAllReturnLikeFirst(): void {
    const rows = this.returnPassengers();
    if (rows.length <= 1) return;
    const first = rows[0];
    this.returnPassengers.set(
      rows.map((row, idx) =>
        idx === 0
          ? row
          : {
              ...row,
              passengerName: first.passengerName,
              idNumber: first.idNumber,
              phone: first.phone || this.bookerPhone(),
            },
      ),
    );
    this.message.info(this.localization.instant('Bookings::Pos:FilledReturnLikeFirst'));
  }

  updateReturnPassenger(index: number, field: keyof PosPassengerInputDto, value: string): void {
    this.returnPassengers.update(list =>
      list.map((item, i) => (i === index ? { ...item, [field]: value } : item)),
    );
  }

  continueFromReturnSeats(): void {
    if (!this.validatePassengerSection(this.bookerPhone(), this.returnPassengers())) {
      return;
    }
    this.enterPaymentStage();
  }

  enterPaymentStage(): void {
    const outbound = this.selectedOutboundTrip();
    if (!outbound) return;

    const isRoundTrip = this.tripType() === TripBookingType.RoundTrip;
    const returnTrip = isRoundTrip ? this.selectedReturnTrip() : null;

    this.stage.set('payment');
    this.loadingPreview.set(true);
    this.cdr.markForCheck();

    this.posService
      .previewPrice({
        outboundTripId: outbound.tripId,
        outboundFromStationId: outbound.fromStationId,
        outboundToStationId: outbound.toStationId,
        outboundSeatCount: this.outboundPassengers().length,
        returnTripId: returnTrip?.tripId,
        returnFromStationId: returnTrip?.fromStationId,
        returnToStationId: returnTrip?.toStationId,
        returnSeatCount: returnTrip ? this.returnPassengers().length : undefined,
      })
      .subscribe({
        next: preview => {
          this.pricePreview.set(preview);
          this.loadingPreview.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loadingPreview.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  backFromPayment(): void {
    if (this.tripType() === TripBookingType.RoundTrip) {
      this.stage.set('return-seats');
    } else {
      this.stage.set('outbound-seats');
    }
  }

  issueTicket(): void {
    const outbound = this.selectedOutboundTrip();
    if (!outbound) return;

    const method = this.paymentMethod();
    let cardLast4: string | undefined;

    if (method === PaymentMethod.Card) {
      const digits = this.cardNumber().replace(/\D/g, '');
      if (digits.length < 12 || digits.length > 19) {
        this.message.warning(this.localization.instant('Bookings::Pos:InvalidCardNumber'));
        return;
      }
      if (!/^(0[1-9]|1[0-2])\/\d{2}$/.test(this.cardExpiry().trim())) {
        this.message.warning(this.localization.instant('Bookings::Pos:InvalidCardExpiry'));
        return;
      }
      if (!/^\d{3,4}$/.test(this.cardCvv().trim())) {
        this.message.warning(this.localization.instant('Bookings::Pos:InvalidCardCvv'));
        return;
      }
      cardLast4 = digits.slice(-4);
    }

    const isRoundTrip = this.tripType() === TripBookingType.RoundTrip;
    const returnTrip = isRoundTrip ? this.selectedReturnTrip() : null;

    this.issuing.set(true);
    this.cdr.markForCheck();

    this.posService
      .issueTicket({
        tripType: this.tripType(),
        bookerPhone: this.bookerPhone().trim(),
        outboundTripId: outbound.tripId,
        outboundFromStationId: outbound.fromStationId,
        outboundToStationId: outbound.toStationId,
        outboundPassengers: this.outboundPassengers().map(p => ({
          passengerName: p.passengerName.trim(),
          idNumber: p.idNumber.trim(),
          phone: p.phone?.trim() || undefined,
          seatNumber: p.seatNumber,
        })),
        returnTripId: returnTrip?.tripId,
        returnFromStationId: returnTrip?.fromStationId,
        returnToStationId: returnTrip?.toStationId,
        returnPassengers: returnTrip
          ? this.returnPassengers().map(p => ({
              passengerName: p.passengerName.trim(),
              idNumber: p.idNumber.trim(),
              phone: p.phone?.trim() || undefined,
              seatNumber: p.seatNumber,
            }))
          : undefined,
        paymentMethod: method,
        cardLast4,
      })
      .subscribe({
        next: booking => {
          this.issuedBooking.set(booking);
          this.issuing.set(false);
          // Wipe client-side sensitive card inputs immediately
          this.cardNumber.set('');
          this.cardExpiry.set('');
          this.cardCvv.set('');
          this.stage.set('ticket');
          this.message.success(
            this.localization.instant('Bookings::Pos:TicketIssuedSuccess', booking.pnr),
          );
          this.cdr.markForCheck();
        },
        error: () => {
          this.issuing.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  printTicket(): void {
    window.print();
  }

  resetWizard(): void {
    this.stage.set('search');
    this.tripType.set(TripBookingType.OneWay);
    this.outboundDate.set(this.todayStr);
    this.returnDate.set(this.tomorrowStr);
    this.outboundTrips.set([]);
    this.outboundSearched.set(false);
    this.selectedOutboundTrip.set(null);
    this.outboundSeatMap.set(null);
    this.selectedOutboundSeats.set([]);
    this.bookerPhone.set('');
    this.outboundPassengers.set([]);
    this.returnTrips.set([]);
    this.returnSearched.set(false);
    this.selectedReturnTrip.set(null);
    this.returnSeatMap.set(null);
    this.selectedReturnSeats.set([]);
    this.returnPassengers.set([]);
    this.pricePreview.set(null);
    this.paymentMethod.set(PaymentMethod.Cash);
    this.cardNumber.set('');
    this.cardExpiry.set('');
    this.cardCvv.set('');
    this.issuedBooking.set(null);
    this.cdr.markForCheck();
  }

  getPassengersByLeg(booking: BookingDetailDto, leg: BookingLegType) {
    return (booking.passengers ?? []).filter(p => p.legType === leg);
  }

  getSeatsListByLeg(booking: BookingDetailDto, leg: BookingLegType): string {
    return this.getPassengersByLeg(booking, leg)
      .map(p => p.seatNumber)
      .join(this.isRtl ? '، ' : ', ');
  }

  private validatePassengerSection(phone: string, passengers: PosPassengerInputDto[]): boolean {
    if (passengers.length === 0) {
      this.message.warning(this.localization.instant('Bookings::Pos:SelectAtLeastOneSeat'));
      return false;
    }

    const cleanPhone = (phone ?? '').trim();
    if (!/^01[0125]\d{8}$/.test(cleanPhone)) {
      this.message.warning(this.localization.instant('Bookings::Pos:InvalidBookerPhone'));
      return false;
    }

    for (let i = 0; i < passengers.length; i++) {
      const p = passengers[i];
      if (!p.passengerName.trim()) {
        this.message.warning(
          this.localization.instant('Bookings::Pos:EnterPassengerNameForSeat', p.seatNumber),
        );
        return false;
      }
      if (!p.idNumber.trim()) {
        this.message.warning(
          this.localization.instant('Bookings::Pos:EnterPassengerIdForSeat', p.seatNumber),
        );
        return false;
      }
    }

    return true;
  }

  private formatDateOffset(days: number): string {
    const d = new Date();
    d.setDate(d.getDate() + days);
    const yyyy = d.getFullYear();
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    return `${yyyy}-${mm}-${dd}`;
  }
}
