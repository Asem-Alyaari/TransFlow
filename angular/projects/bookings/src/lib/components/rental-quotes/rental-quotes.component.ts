import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  FleetVehicleLookupDto,
  QUOTE_STATUS_META,
  RENTAL_BUS_TYPE_LABELS,
  RENTAL_INCLUDED_SERVICES,
  RENTAL_SERVICE_LABEL_KEYS,
  RFQ_PURPOSE_LABELS,
  RFQ_STATUS_META,
  RentalQuoteDto,
  RentalRequestDto,
  RfqStatus,
} from '../../models/bookings.model';
import { RentalQuoteService } from '../../services/rental-quote.service';

@Component({
  selector: 'lib-rental-quotes',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzButtonModule,
    NzSelectModule,
    NzTagModule,
    NzModalModule,
    NzInputModule,
    NzInputNumberModule,
    NzCheckboxModule,
    NzIconModule,
    NzSpinModule,
    NzEmptyModule,
  ],
  templateUrl: './rental-quotes.component.html',
})
export class RentalQuotesComponent implements OnInit {
  private readonly rentalQuoteService = inject(RentalQuoteService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly rfqStatus = RfqStatus;
  readonly rfqStatusMeta = RFQ_STATUS_META;
  readonly quoteStatusMeta = QUOTE_STATUS_META;
  readonly purposeLabels = RFQ_PURPOSE_LABELS;
  readonly busTypeLabels = RENTAL_BUS_TYPE_LABELS;
  readonly availableServices = [...RENTAL_INCLUDED_SERVICES];

  readonly statusOptions = [
    { value: RfqStatus.Open, labelKey: 'Bookings::Enum:RfqStatus.0' },
    { value: RfqStatus.QuotesReceived, labelKey: 'Bookings::Enum:RfqStatus.1' },
    { value: RfqStatus.Awarded, labelKey: 'Bookings::Enum:RfqStatus.2' },
    { value: RfqStatus.Expired, labelKey: 'Bookings::Enum:RfqStatus.3' },
  ];

  getServiceLabel(svc: string): string {
    const key = RENTAL_SERVICE_LABEL_KEYS[svc];
    return key ? this.localization.instant(key) : svc;
  }

  readonly loading = signal(false);
  readonly selectedStatus = signal<RfqStatus | undefined>(undefined);
  readonly requests = signal<RentalRequestDto[]>([]);
  readonly vehiclesLookup = signal<FleetVehicleLookupDto[]>([]);

  // Details Modal
  readonly isDetailsModalOpen = signal(false);
  readonly selectedRequest = signal<RentalRequestDto | null>(null);

  // Submit Quote Modal
  readonly isSubmitModalOpen = signal(false);
  readonly submittingQuote = signal(false);
  readonly quoteVehicleId = signal<string | null>(null);
  readonly quoteTotalPrice = signal<number>(10000);
  readonly quoteIncludes = signal<string[]>(['سائق', 'وقود', 'تكييف']);
  readonly quoteValidUntil = signal<string>('');
  readonly quoteNotes = signal<string>('');

  ngOnInit(): void {
    this.loadRequests();
    this.loadVehicles();
  }

  loadRequests(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.rentalQuoteService.getRequests(this.selectedStatus()).subscribe({
      next: list => {
        this.requests.set(list ?? []);
        this.loading.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  loadVehicles(): void {
    this.rentalQuoteService.getActiveVehiclesLookup().subscribe({
      next: list => {
        this.vehiclesLookup.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  onStatusFilterChange(status: RfqStatus | undefined): void {
    this.selectedStatus.set(status ?? undefined);
    this.loadRequests();
  }

  openDetailsModal(req: RentalRequestDto): void {
    this.selectedRequest.set(req);
    this.isDetailsModalOpen.set(true);
  }

  closeDetailsModal(): void {
    this.isDetailsModalOpen.set(false);
  }

  canSubmitQuote(req: RentalRequestDto): boolean {
    return req.status === RfqStatus.Open || req.status === RfqStatus.QuotesReceived;
  }

  getLatestQuote(req: RentalRequestDto): RentalQuoteDto | null {
    return req.quotes && req.quotes.length > 0 ? req.quotes[0] : null;
  }

  openSubmitQuoteModal(): void {
    const req = this.selectedRequest();
    if (!req || !this.canSubmitQuote(req)) return;

    const vehicles = this.vehiclesLookup();
    this.quoteVehicleId.set(vehicles.length > 0 ? vehicles[0].id : null);
    this.quoteTotalPrice.set(Math.round((req.budgetMin + req.budgetMax) / 2) || 10000);
    this.quoteIncludes.set(['سائق', 'وقود', 'تكييف']);
    const d = new Date();
    d.setDate(d.getDate() + 3);
    this.quoteValidUntil.set(d.toISOString().slice(0, 10));
    this.quoteNotes.set('');
    this.isSubmitModalOpen.set(true);
  }

  isServiceChecked(svc: string): boolean {
    return this.quoteIncludes().includes(svc);
  }

  toggleService(svc: string, checked: boolean): void {
    this.quoteIncludes.update(curr => {
      if (checked) {
        return curr.includes(svc) ? curr : [...curr, svc];
      }
      return curr.filter(s => s !== svc);
    });
  }

  submitQuote(): void {
    const req = this.selectedRequest();
    const vehicleId = this.quoteVehicleId();
    const price = this.quoteTotalPrice();

    if (!req) return;
    if (!vehicleId) {
      this.message.warning(this.localization.instant('Bookings::Quotes:SelectVehicleWarning'));
      return;
    }
    if (price === null || price === undefined || price < 0) {
      this.message.warning(this.localization.instant('Bookings::Quotes:InvalidPriceWarning'));
      return;
    }

    this.submittingQuote.set(true);
    this.cdr.markForCheck();

    this.rentalQuoteService
      .submitQuote(req.id, {
        vehicleId,
        totalPrice: Number(price),
        includedServices: this.quoteIncludes(),
        validUntil: this.quoteValidUntil().trim() || undefined,
        notes: this.quoteNotes().trim() || undefined,
      })
      .subscribe({
        next: () => {
          this.submittingQuote.set(false);
          this.isSubmitModalOpen.set(false);
          this.message.success(this.localization.instant('Bookings::Quotes:SubmittedSuccess'));
          this.rentalQuoteService.getRequest(req.id).subscribe(updated => {
            this.selectedRequest.set(updated);
            this.cdr.markForCheck();
          });
          this.loadRequests();
        },
        error: () => {
          this.submittingQuote.set(false);
          this.cdr.markForCheck();
        },
      });
  }
}
