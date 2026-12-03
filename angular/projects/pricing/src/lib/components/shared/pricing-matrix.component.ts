import {
  ChangeDetectionStrategy,
  Component,
  computed,
  input,
  output,
  signal,
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe } from '@abp/ng.core';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  FARE_CLASS_META,
  FareClass,
  RouteStopDto,
} from '../../models/pricing.model';

export interface MatrixFareItem {
  fromStationId: string;
  toStationId: string;
  fareClass: FareClass;
  distanceKm: number;
  basePrice: number;
  effectivePrice?: number;
}

export interface MatrixCellChangeEvent {
  fromStationId: string;
  toStationId: string;
  fareClass: FareClass;
  basePrice: number;
}

@Component({
  selector: 'lib-pricing-matrix',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    NzTabsModule,
    NzTagModule,
    NzInputNumberModule,
    NzEmptyModule,
    NzTooltipModule,
  ],
  templateUrl: './pricing-matrix.component.html',
})
export class PricingMatrixComponent {
  readonly stations = input<RouteStopDto[]>([]);
  readonly fares = input<MatrixFareItem[]>([]);
  readonly enabledClasses = input<FareClass[]>([
    FareClass.Standard,
    FareClass.FirstClass,
    FareClass.Vip,
  ]);
  readonly readonly = input<boolean>(false);
  readonly multiplier = input<number>(1);

  readonly fareChange = output<MatrixCellChangeEvent>();

  readonly selectedTabIndex = signal(0);
  readonly fareClassMeta = FARE_CLASS_META;

  readonly orderedStations = computed(() =>
    [...this.stations()].sort((a, b) => a.stopOrder - b.stopOrder),
  );

  readonly activeClasses = computed(() => {
    const classes = this.enabledClasses();
    return classes.length > 0 ? classes : [FareClass.Standard];
  });

  readonly fareLookup = computed(() => {
    const map = new Map<string, MatrixFareItem>();
    for (const f of this.fares()) {
      map.set(`${f.fareClass}|${f.fromStationId}|${f.toStationId}`, f);
    }
    return map;
  });

  isCellValid(from: RouteStopDto, to: RouteStopDto): boolean {
    return from.stopOrder < to.stopOrder && from.allowPickup && to.allowDropoff;
  }

  getCellFare(fareClass: FareClass, fromId: string, toId: string): MatrixFareItem | undefined {
    return this.fareLookup().get(`${fareClass}|${fromId}|${toId}`);
  }

  getDistanceKm(from: RouteStopDto, to: RouteStopDto): number {
    return Math.max(1, Number((to.distanceFromOriginKm - from.distanceFromOriginKm).toFixed(2)));
  }

  getDisplayPrice(fare: MatrixFareItem | undefined): number {
    if (!fare) {
      return 0;
    }
    if (fare.effectivePrice !== undefined) {
      return fare.effectivePrice;
    }
    return Number((fare.basePrice * this.multiplier()).toFixed(2));
  }

  onCellPriceChange(
    fromStationId: string,
    toStationId: string,
    fareClass: FareClass,
    newPrice: number | null,
  ): void {
    const sanitized = Math.max(0, Number(newPrice ?? 0));
    this.fareChange.emit({
      fromStationId,
      toStationId,
      fareClass,
      basePrice: sanitized,
    });
  }
}
