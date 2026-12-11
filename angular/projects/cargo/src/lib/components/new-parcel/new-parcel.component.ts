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
import { RouterLink } from '@angular/router';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzRadioModule } from 'ng-zorro-antd/radio';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  CargoPaymentMethod,
  PARCEL_CATEGORY_LABELS,
  PARCEL_STATUS_META,
  PAYMENT_METHOD_LABELS,
  PAYMENT_TERM_LABELS,
  ParcelCategory,
  ParcelPaymentTerm,
  ParcelPriceEstimateDto,
  ParcelShipmentDetailDto,
  StationLookupDto,
} from '../../models/cargo.model';
import { CargoTariffService } from '../../services/cargo-tariff.service';
import { ParcelShipmentService } from '../../services/parcel-shipment.service';

@Component({
  selector: 'lib-new-parcel',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    RouterLink,
    LocalizationPipe,
    PermissionDirective,
    NzAlertModule,
    NzButtonModule,
    NzIconModule,
    NzInputModule,
    NzInputNumberModule,
    NzRadioModule,
    NzSelectModule,
    NzSpinModule,
    NzTagModule,
  ],
  templateUrl: './new-parcel.component.html',
  styles: [
    `
      @media print {
        .no-print {
          display: none !important;
        }
        .print-waybill-sheet {
          border: 2px solid #0f172a !important;
          box-shadow: none !important;
          margin: 0 !important;
          padding: 18px !important;
        }
      }
      .barcode-stripes {
        background: repeating-linear-gradient(
          90deg,
          #0f172a 0px,
          #0f172a 2px,
          transparent 2px,
          transparent 4px,
          #0f172a 4px,
          #0f172a 7px,
          transparent 7px,
          transparent 9px,
          #0f172a 9px,
          #0f172a 10px,
          transparent 10px,
          transparent 13px
        );
      }
    `,
  ],
})
export class NewParcelComponent implements OnInit {
  private readonly parcelService = inject(ParcelShipmentService);
  private readonly tariffService = inject(CargoTariffService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly parcelCategory = ParcelCategory;
  readonly paymentTermEnum = ParcelPaymentTerm;
  readonly paymentMethodEnum = CargoPaymentMethod;
  readonly categoryLabels = PARCEL_CATEGORY_LABELS;
  readonly paymentTermLabels = PAYMENT_TERM_LABELS;
  readonly paymentMethodLabels = PAYMENT_METHOD_LABELS;
  readonly statusMeta = PARCEL_STATUS_META;

  readonly categoryOptions = [
    { value: ParcelCategory.Envelope, labelKey: 'Cargo::Enum:ParcelCategory.0' },
    { value: ParcelCategory.SmallParcel, labelKey: 'Cargo::Enum:ParcelCategory.1' },
    { value: ParcelCategory.MediumParcel, labelKey: 'Cargo::Enum:ParcelCategory.2' },
    { value: ParcelCategory.LargeParcel, labelKey: 'Cargo::Enum:ParcelCategory.3' },
    { value: ParcelCategory.Fragile, labelKey: 'Cargo::Enum:ParcelCategory.4' },
    { value: ParcelCategory.Valuable, labelKey: 'Cargo::Enum:ParcelCategory.5' },
  ];

  readonly paymentMethodOptions = [
    { value: CargoPaymentMethod.Cash, labelKey: 'Cargo::Enum:CargoPaymentMethod.0' },
    { value: CargoPaymentMethod.Card, labelKey: 'Cargo::Enum:CargoPaymentMethod.1' },
    { value: CargoPaymentMethod.Wallet, labelKey: 'Cargo::Enum:CargoPaymentMethod.2' },
  ];

  readonly stations = signal<StationLookupDto[]>([]);
  readonly loadingStations = signal(false);
  readonly estimating = signal(false);
  readonly submitting = signal(false);
  readonly priceEstimate = signal<ParcelPriceEstimateDto | null>(null);
  readonly createdParcel = signal<ParcelShipmentDetailDto | null>(null);

  // Form signals
  readonly senderName = signal('');
  readonly senderPhone = signal('');
  readonly senderIdNumber = signal('');
  readonly receiverName = signal('');
  readonly receiverPhone = signal('');
  readonly receiverIdNumber = signal('');
  readonly originStationId = signal<string | null>(null);
  readonly destinationStationId = signal<string | null>(null);
  readonly category = signal<ParcelCategory>(ParcelCategory.SmallParcel);
  readonly pieceCount = signal<number>(1);
  readonly actualWeightKg = signal<number>(2);
  readonly lengthCm = signal<number | null>(null);
  readonly widthCm = signal<number | null>(null);
  readonly heightCm = signal<number | null>(null);
  readonly declaredValue = signal<number>(0);
  readonly contentDescription = signal('');
  readonly paymentTerm = signal<ParcelPaymentTerm>(ParcelPaymentTerm.Prepaid);
  readonly paymentMethod = signal<CargoPaymentMethod | null>(CargoPaymentMethod.Cash);

  readonly sameStationSelected = computed(
    () =>
      !!this.originStationId() &&
      !!this.destinationStationId() &&
      this.originStationId() === this.destinationStationId(),
  );

  ngOnInit(): void {
    this.loadStations();
    this.recalculateEstimate();
  }

  loadStations(): void {
    this.loadingStations.set(true);
    this.parcelService.getStationsLookup().subscribe({
      next: items => {
        const list = items ?? [];
        this.stations.set(list);
        if (list.length >= 2 && !this.originStationId()) {
          this.originStationId.set(list[0].id);
          this.destinationStationId.set(list[1].id);
        }
        this.loadingStations.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingStations.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onPricingFieldChanged(): void {
    this.recalculateEstimate();
  }

  recalculateEstimate(): void {
    const weight = this.actualWeightKg();
    if (!weight || weight <= 0) {
      this.priceEstimate.set(null);
      return;
    }

    this.estimating.set(true);
    this.tariffService
      .estimateParcelPrice({
        category: this.category(),
        actualWeightKg: weight,
        lengthCm: this.lengthCm(),
        widthCm: this.widthCm(),
        heightCm: this.heightCm(),
        declaredValue: this.declaredValue() || 0,
      })
      .subscribe({
        next: res => {
          this.priceEstimate.set(res);
          this.estimating.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.estimating.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  submit(): void {
    if (
      !this.senderName().trim() ||
      !this.senderPhone().trim() ||
      !this.senderIdNumber().trim() ||
      !this.receiverName().trim() ||
      !this.receiverPhone().trim() ||
      !this.originStationId() ||
      !this.destinationStationId() ||
      !this.contentDescription().trim() ||
      this.actualWeightKg() <= 0 ||
      this.pieceCount() < 1
    ) {
      this.message.warning(this.localization.instant('Cargo::NewParcel:ValidationRequired'));
      return;
    }

    if (this.sameStationSelected()) {
      this.message.warning(this.localization.instant('Cargo::NewParcel:SameStationError'));
      return;
    }

    if (this.paymentTerm() === ParcelPaymentTerm.Prepaid && this.paymentMethod() === null) {
      this.message.warning(this.localization.instant('Cargo::NewParcel:PaymentMethodRequired'));
      return;
    }

    this.submitting.set(true);
    this.cdr.markForCheck();

    this.parcelService
      .create({
        senderName: this.senderName().trim(),
        senderPhone: this.senderPhone().trim(),
        senderIdNumber: this.senderIdNumber().trim(),
        receiverName: this.receiverName().trim(),
        receiverPhone: this.receiverPhone().trim(),
        receiverIdNumber: this.receiverIdNumber().trim() || undefined,
        originStationId: this.originStationId()!,
        destinationStationId: this.destinationStationId()!,
        category: this.category(),
        pieceCount: this.pieceCount(),
        actualWeightKg: this.actualWeightKg(),
        lengthCm: this.lengthCm() && this.lengthCm()! > 0 ? this.lengthCm() : null,
        widthCm: this.widthCm() && this.widthCm()! > 0 ? this.widthCm() : null,
        heightCm: this.heightCm() && this.heightCm()! > 0 ? this.heightCm() : null,
        declaredValue: this.declaredValue() || 0,
        contentDescription: this.contentDescription().trim(),
        paymentTerm: this.paymentTerm(),
        paymentMethod:
          this.paymentTerm() === ParcelPaymentTerm.Prepaid ? this.paymentMethod() : null,
      })
      .subscribe({
        next: created => {
          this.createdParcel.set(created);
          this.submitting.set(false);
          this.message.success(
            this.localization.instant('Cargo::NewParcel:CreatedSuccess', created.waybillNumber),
          );
          this.cdr.markForCheck();
        },
        error: () => {
          this.submitting.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  printWaybill(): void {
    window.print();
  }

  startNew(): void {
    this.createdParcel.set(null);
    this.senderName.set('');
    this.senderPhone.set('');
    this.senderIdNumber.set('');
    this.receiverName.set('');
    this.receiverPhone.set('');
    this.receiverIdNumber.set('');
    this.pieceCount.set(1);
    this.actualWeightKg.set(2);
    this.lengthCm.set(null);
    this.widthCm.set(null);
    this.heightCm.set(null);
    this.declaredValue.set(0);
    this.contentDescription.set('');
    this.paymentTerm.set(ParcelPaymentTerm.Prepaid);
    this.paymentMethod.set(CargoPaymentMethod.Cash);
    this.recalculateEstimate();
    this.cdr.markForCheck();
  }
}
