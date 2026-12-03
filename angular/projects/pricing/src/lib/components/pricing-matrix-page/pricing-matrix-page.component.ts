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
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  ALLOWED_SEASON_ICONS,
  FARE_CLASS_META,
  FareClass,
  PricingPreviewDto,
  RoutePricingLookupDto,
  RoutePricingMatrixDto,
  SeasonalFactorDto,
  SegmentFareDto,
} from '../../models/pricing.model';
import { RoutePricingService } from '../../services/route-pricing.service';
import { SeasonalFactorService } from '../../services/seasonal-factor.service';
import {
  MatrixCellChangeEvent,
  PricingMatrixComponent,
} from '../shared/pricing-matrix.component';

@Component({
  selector: 'lib-pricing-matrix-page',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzSelectModule,
    NzButtonModule,
    NzTagModule,
    NzTabsModule,
    NzTableModule,
    NzSwitchModule,
    NzModalModule,
    NzPopconfirmModule,
    NzInputModule,
    NzInputNumberModule,
    NzStatisticModule,
    NzSpinModule,
    NzIconModule,
    PricingMatrixComponent,
  ],
  templateUrl: './pricing-matrix-page.component.html',
})
export class PricingMatrixPageComponent implements OnInit {
  private readonly routePricingService = inject(RoutePricingService);
  private readonly seasonalFactorService = inject(SeasonalFactorService);
  private readonly message = inject(NzMessageService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly localization = inject(LocalizationService);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly activeTabIndex = signal(0);

  // Top filters
  readonly routesLookup = signal<RoutePricingLookupDto[]>([]);
  readonly selectedRouteId = signal<string | null>(null);
  readonly selectedClasses = signal<FareClass[]>([
    FareClass.Standard,
    FareClass.FirstClass,
    FareClass.Vip,
  ]);
  readonly matrixData = signal<RoutePricingMatrixDto | null>(null);
  readonly localFares = signal<SegmentFareDto[]>([]);
  readonly hasUnsavedChanges = signal(false);

  // Tab 2: Seasons management
  readonly seasons = signal<SeasonalFactorDto[]>([]);
  readonly seasonsLoading = signal(false);
  readonly isSeasonModalOpen = signal(false);
  readonly editingSeasonId = signal<string | null>(null);
  readonly seasonLabel = signal('');
  readonly seasonIcon = signal('☀️');
  readonly seasonMultiplier = signal(1.0);
  readonly seasonStartTime = signal('');
  readonly seasonEndTime = signal('');
  readonly seasonIsActive = signal(true);
  readonly seasonSaving = signal(false);

  // Tab 3: Preview
  readonly previewSeasonId = signal<string | null>(null);
  readonly previewData = signal<PricingPreviewDto | null>(null);
  readonly previewLoading = signal(false);

  readonly fareClassMeta = FARE_CLASS_META;
  readonly allFareClasses = [FareClass.Standard, FareClass.FirstClass, FareClass.Vip];
  readonly allowedIcons = ALLOWED_SEASON_ICONS;

  readonly activeSeasons = computed(() => this.seasons().filter(s => s.isActive));

  readonly visiblePriceCount = computed(() => {
    const classes = this.selectedClasses();
    return this.localFares().filter(f => classes.includes(f.fareClass)).length;
  });

  ngOnInit(): void {
    this.loadRoutesAndSeasons();
  }

  loadRoutesAndSeasons(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.routePricingService.getRoutesLookup().subscribe({
      next: routes => {
        this.routesLookup.set(routes ?? []);
        if ((routes ?? []).length > 0 && !this.selectedRouteId()) {
          const firstId = routes[0].routeId;
          this.selectedRouteId.set(firstId);
          this.loadMatrix(firstId);
        } else {
          this.loading.set(false);
          this.cdr.markForCheck();
        }
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });

    this.loadSeasons();
  }

  loadSeasons(): void {
    this.seasonsLoading.set(true);
    this.seasonalFactorService.getList().subscribe({
      next: list => {
        this.seasons.set(list ?? []);
        this.seasonsLoading.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.seasonsLoading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onRouteChange(routeId: string): void {
    this.selectedRouteId.set(routeId);
    this.loadMatrix(routeId);
  }

  loadMatrix(routeId: string): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.routePricingService.getByRoute(routeId).subscribe({
      next: matrix => {
        this.matrixData.set(matrix);
        this.localFares.set([...(matrix.fares ?? [])]);
        this.hasUnsavedChanges.set(false);
        this.loading.set(false);
        if (this.activeTabIndex() === 2) {
          this.loadPreview();
        }
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  toggleClassFilter(fc: FareClass): void {
    const current = this.selectedClasses();
    if (current.includes(fc)) {
      if (current.length === 1) {
        return; // Keep at least 1 active class
      }
      this.selectedClasses.set(current.filter(c => c !== fc));
    } else {
      this.selectedClasses.set([...current, fc].sort((a, b) => a - b));
    }
    if (this.activeTabIndex() === 2) {
      this.loadPreview();
    }
  }

  isClassSelected(fc: FareClass): boolean {
    return this.selectedClasses().includes(fc);
  }

  onCellFareChange(evt: MatrixCellChangeEvent): void {
    const routeId = this.selectedRouteId();
    if (!routeId) return;

    this.localFares.update(list => {
      const idx = list.findIndex(
        f =>
          f.fromStationId === evt.fromStationId &&
          f.toStationId === evt.toStationId &&
          f.fareClass === evt.fareClass,
      );
      if (idx >= 0) {
        const copy = [...list];
        copy[idx] = { ...copy[idx], basePrice: evt.basePrice };
        return copy;
      }
      return [
        ...list,
        {
          id: '',
          routeId,
          fromStationId: evt.fromStationId,
          toStationId: evt.toStationId,
          fromStopOrder: 0,
          toStopOrder: 0,
          fareClass: evt.fareClass,
          distanceKm: 0,
          basePrice: evt.basePrice,
        },
      ];
    });
    this.hasUnsavedChanges.set(true);
  }

  cancelEdits(): void {
    const original = this.matrixData();
    if (!original) return;
    this.localFares.set([...(original.fares ?? [])]);
    this.hasUnsavedChanges.set(false);
    this.message.info(this.localization.instant('Pricing::MatrixPage:InfoReverted'));
    this.cdr.markForCheck();
  }

  saveMatrix(): void {
    const routeId = this.selectedRouteId();
    const matrix = this.matrixData();
    if (!routeId || !matrix) return;

    this.saving.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .saveMatrix({
        routeId,
        enabledClasses: this.selectedClasses(),
        standardRatePerKm: matrix.standardRatePerKm,
        firstClassRatePerKm: matrix.firstClassRatePerKm,
        vipRatePerKm: matrix.vipRatePerKm,
        fares: this.localFares().map(f => ({
          fromStationId: f.fromStationId,
          toStationId: f.toStationId,
          fareClass: f.fareClass,
          basePrice: f.basePrice,
        })),
        activate: matrix.isActivated,
      })
      .subscribe({
        next: updated => {
          this.matrixData.set(updated);
          this.localFares.set([...(updated.fares ?? [])]);
          this.hasUnsavedChanges.set(false);
          this.saving.set(false);
          this.message.success(
            this.localization.instant('Pricing::MatrixPage:SuccessMatrixSaved'),
          );
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  autoGenerateCurrentRoute(): void {
    const routeId = this.selectedRouteId();
    const matrix = this.matrixData();
    if (!routeId || !matrix) return;

    const rateByClass: Record<FareClass, number> = {
      [FareClass.Standard]: matrix.standardRatePerKm || 1.0,
      [FareClass.FirstClass]: matrix.firstClassRatePerKm || 1.4,
      [FareClass.Vip]: matrix.vipRatePerKm || 1.8,
    };

    this.saving.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .autoGenerate({
        routeId,
        classes: this.selectedClasses().map(fc => ({
          fareClass: fc,
          pricePerKm: rateByClass[fc],
        })),
        activate: matrix.isActivated,
      })
      .subscribe({
        next: updated => {
          this.matrixData.set(updated);
          this.localFares.set([...(updated.fares ?? [])]);
          this.hasUnsavedChanges.set(false);
          this.saving.set(false);
          this.message.success(
            this.localization.instant('Pricing::MatrixPage:SuccessAutoGenerated'),
          );
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  applyBulk(deltaPercent: number): void {
    const routeId = this.selectedRouteId();
    if (!routeId) return;

    this.saving.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .applyBulkAdjustment({
        routeId,
        deltaPercent,
        classes: this.selectedClasses(),
      })
      .subscribe({
        next: updated => {
          this.matrixData.set(updated);
          this.localFares.set([...(updated.fares ?? [])]);
          this.hasUnsavedChanges.set(false);
          this.saving.set(false);
          const sign = deltaPercent > 0 ? '+' : '';
          this.message.success(
            this.localization.instant(
              'Pricing::MatrixPage:SuccessBulkAdjusted',
              `${sign}${deltaPercent}`,
            ),
          );
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  onTabChange(index: number): void {
    this.activeTabIndex.set(index);
    if (index === 2) {
      this.loadPreview();
    }
  }

  loadPreview(): void {
    const routeId = this.selectedRouteId();
    if (!routeId) return;

    this.previewLoading.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .getPreview(routeId, this.previewSeasonId() ?? undefined, this.selectedClasses())
      .subscribe({
        next: preview => {
          this.previewData.set(preview);
          this.previewLoading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.previewLoading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  onPreviewSeasonChange(seasonId: string | null): void {
    this.previewSeasonId.set(seasonId);
    this.loadPreview();
  }

  // Seasons CRUD
  openAddSeasonModal(): void {
    this.editingSeasonId.set(null);
    this.seasonLabel.set('');
    this.seasonIcon.set('☀️');
    this.seasonMultiplier.set(1.15);
    this.seasonStartTime.set('');
    this.seasonEndTime.set('');
    this.seasonIsActive.set(true);
    this.isSeasonModalOpen.set(true);
  }

  openEditSeasonModal(season: SeasonalFactorDto): void {
    this.editingSeasonId.set(season.id);
    this.seasonLabel.set(season.label);
    this.seasonIcon.set(season.icon || '☀️');
    this.seasonMultiplier.set(season.multiplier);
    this.seasonStartTime.set(season.startTime ?? '');
    this.seasonEndTime.set(season.endTime ?? '');
    this.seasonIsActive.set(season.isActive);
    this.isSeasonModalOpen.set(true);
  }

  saveSeasonModal(): void {
    const label = this.seasonLabel().trim();
    if (!label) {
      this.message.warning(this.localization.instant('Pricing::MatrixPage:WarnEnterSeasonName'));
      return;
    }

    const payload = {
      label,
      icon: this.seasonIcon(),
      multiplier: this.seasonMultiplier(),
      startTime: this.seasonStartTime().trim() || undefined,
      endTime: this.seasonEndTime().trim() || undefined,
      isActive: this.seasonIsActive(),
    };

    this.seasonSaving.set(true);
    this.cdr.markForCheck();

    const id = this.editingSeasonId();
    const request$ = id
      ? this.seasonalFactorService.update(id, payload)
      : this.seasonalFactorService.create(payload);

    request$.subscribe({
      next: () => {
        this.seasonSaving.set(false);
        this.isSeasonModalOpen.set(false);
        this.message.success(
          this.localization.instant(
            id ? 'Pricing::MatrixPage:SuccessSeasonUpdated' : 'Pricing::MatrixPage:SuccessSeasonAdded',
          ),
        );
        this.loadSeasons();
      },
      error: () => {
        this.seasonSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  toggleSeasonActive(season: SeasonalFactorDto): void {
    this.seasonalFactorService.toggleActive(season.id).subscribe({
      next: updated => {
        this.seasons.update(list => list.map(s => (s.id === updated.id ? updated : s)));
        this.message.success(
          this.localization.instant(
            updated.isActive
              ? 'Pricing::MatrixPage:SuccessSeasonActivated'
              : 'Pricing::MatrixPage:SuccessSeasonDeactivated',
          ),
        );
        this.cdr.markForCheck();
      },
    });
  }

  deleteSeason(id: string): void {
    this.seasonalFactorService.delete(id).subscribe({
      next: () => {
        this.seasons.update(list => list.filter(s => s.id !== id));
        this.message.success(this.localization.instant('Pricing::MatrixPage:SuccessSeasonDeleted'));
        this.cdr.markForCheck();
      },
    });
  }

  getDeltaBadgeText(multiplier: number): string {
    const pct = Math.round((multiplier - 1) * 100);
    if (pct > 0) return `+${pct}%`;
    if (pct < 0) return `${pct}%`;
    return '0%';
  }

  getDeltaBadgeColor(multiplier: number): string {
    if (multiplier > 1) return 'orange';
    if (multiplier < 1) return 'blue';
    return 'default';
  }
}
