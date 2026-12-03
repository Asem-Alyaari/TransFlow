import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  ManifestPassengerDto,
  ManifestTripLookupDto,
  TripManifestDto,
  TripStatus,
} from '../../models/operations.model';
import { ManifestService } from '../../services/manifest.service';

@Component({
  selector: 'lib-manifest',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzSelectModule,
    NzSwitchModule,
    NzIconModule,
    NzSpinModule,
    NzEmptyModule,
  ],
  templateUrl: './manifest.component.html',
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
export class ManifestComponent implements OnInit {
  private readonly manifestService = inject(ManifestService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly tripsLookup = signal<ManifestTripLookupDto[]>([]);
  readonly selectedTripId = signal<string | null>(null);
  readonly manifest = signal<TripManifestDto | null>(null);
  readonly loading = signal(false);
  readonly checkingAll = signal(false);

  ngOnInit(): void {
    this.loadTripsLookup();
  }

  loadTripsLookup(): void {
    this.manifestService.getTripsLookup().subscribe({
      next: items => {
        this.tripsLookup.set(items ?? []);
        if (items.length > 0 && !this.selectedTripId()) {
          // Select first trip (prefers trips that likely have passengers, e.g. 3rd/2nd or 1st)
          const scheduledOrRunning = items.find(
            t => t.status === TripStatus.Scheduled || t.status === TripStatus.Running,
          );
          const defaultTrip = scheduledOrRunning ?? items[0];
          this.selectedTripId.set(defaultTrip.id);
          this.loadManifest(defaultTrip.id);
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

    this.manifestService.getByTrip(tripId).subscribe({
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

  toggleCheckIn(passenger: ManifestPassengerDto): void {
    this.manifestService.toggleCheckIn(passenger.id).subscribe(updated => {
      const current = this.manifest();
      if (!current) return;

      const updatedList = current.passengers.map(p => (p.id === updated.id ? updated : p));
      const checkedInCount = updatedList.filter(p => p.isCheckedIn).length;

      this.manifest.set({
        ...current,
        passengers: updatedList,
        checkedInCount,
        notCheckedInCount: updatedList.length - checkedInCount,
        totalCount: updatedList.length,
      });

      this.message.success(
        this.localization.instant(
          updated.isCheckedIn
            ? 'Operations::Manifest:PassengerCheckedInSuccess'
            : 'Operations::Manifest:PassengerUncheckedSuccess',
          updated.passengerName,
        ),
      );
      this.cdr.markForCheck();
    });
  }

  checkInAll(): void {
    const tripId = this.selectedTripId();
    if (!tripId) return;

    this.checkingAll.set(true);
    this.cdr.markForCheck();

    this.manifestService.checkInAll(tripId).subscribe({
      next: updated => {
        this.manifest.set(updated);
        this.checkingAll.set(false);
        this.message.success(
          this.localization.instant('Operations::Manifest:AllCheckedInSuccess'),
        );
        this.cdr.markForCheck();
      },
      error: () => {
        this.checkingAll.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  printManifest(): void {
    window.print();
  }

  getStatusLabel(status: TripStatus): string {
    switch (status) {
      case TripStatus.Scheduled:
        return this.localization.instant('Operations::Enum:TripStatus.0');
      case TripStatus.Running:
        return this.localization.instant('Operations::Enum:TripStatus.1');
      case TripStatus.Completed:
        return this.localization.instant('Operations::Enum:TripStatus.2');
      case TripStatus.Cancelled:
        return this.localization.instant('Operations::Enum:TripStatus.3');
    }
  }
}
