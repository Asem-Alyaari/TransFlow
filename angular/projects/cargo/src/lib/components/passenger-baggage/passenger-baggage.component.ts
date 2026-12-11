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
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  BAGGAGE_STATUS_META,
  BaggageExcessCalculationDto,
  BaggagePnrLookupResultDto,
  BaggageStatus,
  BookingStatus,
  CargoPaymentMethod,
  FARE_CLASS_LABELS,
  PassengerBaggageDto,
} from '../../models/cargo.model';
import { PassengerBaggageService } from '../../services/passenger-baggage.service';

@Component({
  selector: 'lib-passenger-baggage',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzAlertModule,
    NzButtonModule,
    NzIconModule,
    NzInputModule,
    NzInputNumberModule,
    NzModalModule,
    NzPopconfirmModule,
    NzRadioModule,
    NzSelectModule,
    NzSpinModule,
    NzTableModule,
    NzTagModule,
  ],
  templateUrl: './passenger-baggage.component.html',
  styles: [
    `
      @media print {
        .no-print {
          display: none !important;
        }
        .print-bag-tag {
          border: 2px solid #0f172a !important;
          box-shadow: none !important;
          padding: 16px !important;
        }
      }
    `,
  ],
})
export class PassengerBaggageComponent implements OnInit {
  private readonly baggageService = inject(PassengerBaggageService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly baggageStatus = BaggageStatus;
  readonly statusMeta = BAGGAGE_STATUS_META;
  readonly fareClassLabels = FARE_CLASS_LABELS;

  readonly statusOptions = [
    { value: BaggageStatus.CheckedIn, labelKey: 'Cargo::Enum:BaggageStatus.0' },
    { value: BaggageStatus.Loaded, labelKey: 'Cargo::Enum:BaggageStatus.1' },
    { value: BaggageStatus.Delivered, labelKey: 'Cargo::Enum:BaggageStatus.2' },
    { value: BaggageStatus.Lost, labelKey: 'Cargo::Enum:BaggageStatus.3' },
    { value: BaggageStatus.Cancelled, labelKey: 'Cargo::Enum:BaggageStatus.4' },
  ];

  readonly paymentMethodOptions = [
    { value: CargoPaymentMethod.Cash, labelKey: 'Cargo::Enum:CargoPaymentMethod.0' },
    { value: CargoPaymentMethod.Card, labelKey: 'Cargo::Enum:CargoPaymentMethod.1' },
    { value: CargoPaymentMethod.Wallet, labelKey: 'Cargo::Enum:CargoPaymentMethod.2' },
  ];

  // Lookup & Check-in
  readonly pnrInput = signal('');
  readonly lookingUp = signal(false);
  readonly lookupResult = signal<BaggagePnrLookupResultDto | null>(null);
  readonly pieceCount = signal<number>(1);
  readonly totalWeightKg = signal<number>(15);
  readonly notes = signal('');
  readonly paymentMethod = signal<CargoPaymentMethod>(CargoPaymentMethod.Cash);
  readonly excessCalc = signal<BaggageExcessCalculationDto | null>(null);
  readonly checkingIn = signal(false);

  // Printable Bag Tag Modal
  readonly isTagModalOpen = signal(false);
  readonly issuedBaggage = signal<PassengerBaggageDto | null>(null);

  // List state
  readonly records = signal<PassengerBaggageDto[]>([]);
  readonly totalCount = signal(0);
  readonly loadingList = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly filter = signal('');
  readonly selectedStatus = signal<BaggageStatus | undefined>(undefined);

  readonly isBookingIneligible = computed(() => {
    const res = this.lookupResult();
    if (!res) return false;
    return (
      res.booking.status === BookingStatus.Cancelled ||
      res.booking.status === BookingStatus.Refunded
    );
  });

  ngOnInit(): void {
    this.loadList();
  }

  lookupPnr(): void {
    const pnr = this.pnrInput().trim();
    if (!pnr) return;

    this.lookingUp.set(true);
    this.lookupResult.set(null);
    this.excessCalc.set(null);
    this.cdr.markForCheck();

    this.baggageService.lookupByPnr(pnr).subscribe({
      next: res => {
        this.lookupResult.set(res);
        this.lookingUp.set(false);
        this.recalculateExcess();
        this.cdr.markForCheck();
      },
      error: () => {
        this.lookingUp.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  recalculateExcess(): void {
    const res = this.lookupResult();
    if (!res || this.totalWeightKg() <= 0 || this.pieceCount() < 1) {
      this.excessCalc.set(null);
      return;
    }

    this.baggageService
      .calculateExcess({
        fareClass: res.booking.fareClass,
        passengerCount: res.booking.outboundPassengerCount,
        pieceCount: this.pieceCount(),
        totalWeightKg: this.totalWeightKg(),
      })
      .subscribe(calc => {
        this.excessCalc.set(calc);
        this.cdr.markForCheck();
      });
  }

  checkIn(): void {
    const res = this.lookupResult();
    if (!res || this.isBookingIneligible()) return;

    const excessFee = this.excessCalc()?.excessFee ?? 0;

    this.checkingIn.set(true);
    this.baggageService
      .checkIn({
        pnr: res.booking.pnr,
        pieceCount: this.pieceCount(),
        totalWeightKg: this.totalWeightKg(),
        paymentMethod: excessFee > 0 ? this.paymentMethod() : null,
        notes: this.notes().trim() || undefined,
      })
      .subscribe({
        next: created => {
          this.checkingIn.set(false);
          this.issuedBaggage.set(created);
          this.isTagModalOpen.set(true);
          this.notes.set('');
          this.message.success(
            this.localization.instant('Cargo::Baggage:CheckInSuccess', created.bagTagNumber),
          );
          this.lookupPnr();
          this.loadList();
        },
        error: () => {
          this.checkingIn.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  printTag(): void {
    window.print();
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    this.loadList();
  }

  onFilterChange(): void {
    this.pageIndex.set(1);
    this.loadList();
  }

  loadList(): void {
    this.loadingList.set(true);
    this.cdr.markForCheck();

    this.baggageService
      .getList({
        filter: this.filter().trim() || undefined,
        status: this.selectedStatus(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.records.set(res.items ?? []);
          this.totalCount.set(res.totalCount ?? 0);
          this.loadingList.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loadingList.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  changeStatus(item: PassengerBaggageDto, targetStatus: BaggageStatus): void {
    this.baggageService.updateStatus(item.id, { status: targetStatus }).subscribe(() => {
      this.message.success(this.localization.instant('Cargo::Baggage:StatusUpdatedSuccess'));
      this.loadList();
    });
  }
}
