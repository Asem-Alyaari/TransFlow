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
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzProgressModule } from 'ng-zorro-antd/progress';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  BAGGAGE_STATUS_META,
  OperationsTripLookupDto,
  PARCEL_CATEGORY_LABELS,
  PARCEL_STATUS_META,
  TRIP_STATUS_LABELS,
  TripCargoManifestDto,
  TripStatus,
} from '../../models/cargo.model';
import { CargoManifestService } from '../../services/cargo-manifest.service';

@Component({
  selector: 'lib-cargo-manifest',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzButtonModule,
    NzEmptyModule,
    NzIconModule,
    NzProgressModule,
    NzSelectModule,
    NzSpinModule,
    NzTableModule,
    NzTagModule,
  ],
  templateUrl: './cargo-manifest.component.html',
  styles: [
    `
      @media print {
        .no-print {
          display: none !important;
        }
        .print-only-header {
          display: block !important;
        }
      }
      .print-only-header {
        display: none;
      }
    `,
  ],
})
export class CargoManifestComponent implements OnInit {
  private readonly manifestService = inject(CargoManifestService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly parcelStatusMeta = PARCEL_STATUS_META;
  readonly baggageStatusMeta = BAGGAGE_STATUS_META;
  readonly categoryLabels = PARCEL_CATEGORY_LABELS;
  readonly tripStatusLabels = TRIP_STATUS_LABELS;

  readonly tripsLookup = signal<OperationsTripLookupDto[]>([]);
  readonly selectedTripId = signal<string | null>(null);
  readonly manifest = signal<TripCargoManifestDto | null>(null);
  readonly loading = signal(false);

  ngOnInit(): void {
    this.loadTripsLookup();
  }

  loadTripsLookup(): void {
    this.manifestService.getTripsLookup().subscribe({
      next: items => {
        const list = items ?? [];
        this.tripsLookup.set(list);
        if (list.length > 0 && !this.selectedTripId()) {
          const withCargo =
            list.find(t => t.bookedCargoWeightKg > 0) ??
            list.find(t => t.status === TripStatus.Scheduled || t.status === TripStatus.Running) ??
            list[0];
          this.selectedTripId.set(withCargo.id);
          this.loadManifest(withCargo.id);
        }
        this.cdr.markForCheck();
      },
    });
  }

  onTripSelected(tripId: string): void {
    this.selectedTripId.set(tripId);
    if (tripId) {
      this.loadManifest(tripId);
    } else {
      this.manifest.set(null);
      this.cdr.markForCheck();
    }
  }

  loadManifest(tripId: string): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.manifestService.getTripManifest(tripId).subscribe({
      next: data => {
        this.manifest.set(data);
        this.loading.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  printManifest(): void {
    window.print();
  }

  getTripStatusLabel(status: TripStatus): string {
    return this.localization.instant(this.tripStatusLabels[status]);
  }
}
