import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService } from '@abp/ng.core';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  FARE_CLASS_META,
  FareClass,
  RoutePricingMatrixDto,
  SeasonalFactorDto,
} from '../../models/pricing.model';

@Component({
  selector: 'lib-live-price-preview',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    NzSelectModule,
    NzInputNumberModule,
    NzTagModule,
    NzIconModule,
  ],
  templateUrl: './live-price-preview.component.html',
})
export class LivePricePreviewComponent {
  private readonly localization = inject(LocalizationService);
  readonly matrix = input<RoutePricingMatrixDto | null>(null);
  readonly seasons = input<SeasonalFactorDto[]>([]);

  readonly fromStationId = signal<string | null>(null);
  readonly toStationId = signal<string | null>(null);
  readonly selectedClass = signal<FareClass>(FareClass.Standard);
  readonly selectedSeasonId = signal<string | null>(null);
  readonly seatCount = signal<number>(1);

  readonly fareClassMeta = FARE_CLASS_META;

  constructor() {
    effect(() => {
      const m = this.matrix();
      if (!m || m.stations.length < 2) {
        return;
      }
      const ordered = [...m.stations].sort((a, b) => a.stopOrder - b.stopOrder);
      const validFrom = ordered.find(s => s.allowPickup) ?? ordered[0];
      const validTo = [...ordered].reverse().find(s => s.allowDropoff) ?? ordered[ordered.length - 1];

      if (!this.fromStationId() || !ordered.some(s => s.stationId === this.fromStationId())) {
        this.fromStationId.set(validFrom.stationId);
      }
      if (!this.toStationId() || !ordered.some(s => s.stationId === this.toStationId())) {
        this.toStationId.set(validTo.stationId);
      }
      if (m.enabledClasses.length > 0 && !m.enabledClasses.includes(this.selectedClass())) {
        this.selectedClass.set(m.enabledClasses[0]);
      }
    });
  }

  readonly orderedStations = computed(() => {
    const m = this.matrix();
    return m ? [...m.stations].sort((a, b) => a.stopOrder - b.stopOrder) : [];
  });

  readonly validDestinationStations = computed(() => {
    const stations = this.orderedStations();
    const fromId = this.fromStationId();
    const fromStop = stations.find(s => s.stationId === fromId);
    if (!fromStop) {
      return stations;
    }
    return stations.filter(s => s.stopOrder > fromStop.stopOrder && s.allowDropoff);
  });

  readonly quote = computed(() => {
    const m = this.matrix();
    const fromId = this.fromStationId();
    const toId = this.toStationId();
    const fc = this.selectedClass();
    if (!m || !fromId || !toId) {
      return null;
    }

    const fare = m.fares.find(
      f => f.fromStationId === fromId && f.toStationId === toId && f.fareClass === fc,
    );
    const unitBasePrice = fare?.basePrice ?? 0;
    const season = this.seasons().find(s => s.id === this.selectedSeasonId());
    const multiplier = season?.multiplier ?? 1.0;
    const seats = Math.max(1, this.seatCount());
    const baseTotal = Number((unitBasePrice * multiplier * seats).toFixed(2));
    const serviceFeePercent = m.serviceFeePercent ?? 5;
    const serviceFeeAmount = Number(((baseTotal * serviceFeePercent) / 100).toFixed(2));
    const grandTotal = Number((baseTotal + serviceFeeAmount).toFixed(2));

    return {
      hasFare: !!fare,
      distanceKm: fare?.distanceKm ?? 0,
      unitBasePrice,
      multiplier,
      seasonLabel: season?.label ?? this.localization.instant('Pricing::LivePreview:BasePriceLabel'),
      baseTotal,
      serviceFeePercent,
      serviceFeeAmount,
      grandTotal,
    };
  });
}
