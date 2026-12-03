import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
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
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStepsModule } from 'ng-zorro-antd/steps';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  ClassRateInputDto,
  FARE_CLASS_META,
  FareClass,
  RoutePricingLookupDto,
  RoutePricingMatrixDto,
  SeasonalFactorDto,
  SegmentFareDto,
} from '../../models/pricing.model';
import { RoutePricingService } from '../../services/route-pricing.service';
import { SeasonalFactorService } from '../../services/seasonal-factor.service';
import { LivePricePreviewComponent } from '../shared/live-price-preview.component';
import {
  MatrixCellChangeEvent,
  PricingMatrixComponent,
} from '../shared/pricing-matrix.component';

@Component({
  selector: 'lib-pricing-wizard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzStepsModule,
    NzSelectModule,
    NzTagModule,
    NzButtonModule,
    NzInputNumberModule,
    NzInputModule,
    NzModalModule,
    NzTableModule,
    NzPopconfirmModule,
    NzSpinModule,
    NzIconModule,
    NzAlertModule,
    PricingMatrixComponent,
    LivePricePreviewComponent,
  ],
  templateUrl: './pricing-wizard.component.html',
})
export class PricingWizardComponent implements OnInit {
  private readonly routePricingService = inject(RoutePricingService);
  private readonly seasonalFactorService = inject(SeasonalFactorService);
  private readonly message = inject(NzMessageService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly localization = inject(LocalizationService);

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly routesLookup = signal<RoutePricingLookupDto[]>([]);
  readonly seasons = signal<SeasonalFactorDto[]>([]);
  readonly activeSeasons = computed(() => this.seasons().filter(s => s.isActive));

  // Wizard vs Activated view
  readonly wizardMode = signal(true);
  readonly wizardStep = signal(0);
  readonly selectedRouteId = signal<string | null>(null);
  readonly matrixData = signal<RoutePricingMatrixDto | null>(null);
  readonly localFares = signal<SegmentFareDto[]>([]);
  readonly hasUnsavedChanges = signal(false);

  // Step 2: Classes & rates
  readonly selectedClasses = signal<FareClass[]>([
    FareClass.Standard,
    FareClass.FirstClass,
    FareClass.Vip,
  ]);
  readonly classRates = signal<Record<FareClass, number>>({
    [FareClass.Standard]: 1.0,
    [FareClass.FirstClass]: 1.4,
    [FareClass.Vip]: 1.8,
  });

  // Quick Seasonal Factors Modal
  readonly isSeasonsModalOpen = signal(false);
  readonly seasonSaving = signal(false);
  readonly quickSeasonName = signal('');
  readonly quickSeasonMultiplier = signal(1.15);
  readonly quickSeasonStartTime = signal('');
  readonly quickSeasonEndTime = signal('');

  readonly fareClassMeta = FARE_CLASS_META;
  readonly allFareClasses = [FareClass.Standard, FareClass.FirstClass, FareClass.Vip];

  readonly selectedRouteLookup = computed(
    () => this.routesLookup().find(r => r.routeId === this.selectedRouteId()) ?? null,
  );

  readonly stationColors = ['blue', 'cyan', 'geekblue', 'purple', 'green', 'orange'];

  ngOnInit(): void {
    this.loadInitialData();
  }

  loadInitialData(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.routePricingService.getRoutesLookup().subscribe({
      next: routes => {
        this.routesLookup.set(routes ?? []);
        const activated = (routes ?? []).find(r => r.isPricingActivated);
        if (activated && !this.selectedRouteId()) {
          this.selectedRouteId.set(activated.routeId);
          this.loadRouteMatrix(activated.routeId, switchToActivatedIfActive => {
            if (switchToActivatedIfActive) {
              this.wizardMode.set(false);
            }
          });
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
    this.seasonalFactorService.getActiveList().subscribe({
      next: list => {
        this.seasons.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  onRouteSelected(routeId: string | null): void {
    this.selectedRouteId.set(routeId);
    if (!routeId) {
      this.matrixData.set(null);
      this.localFares.set([]);
      return;
    }

    this.loadRouteMatrix(routeId, isActivated => {
      if (isActivated && !this.wizardMode()) {
        this.wizardMode.set(false);
      }
    });
  }

  private loadRouteMatrix(routeId: string, onLoaded?: (isActivated: boolean) => void): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.routePricingService.getByRoute(routeId).subscribe({
      next: matrix => {
        this.applyLoadedMatrix(matrix);
        this.loading.set(false);
        onLoaded?.(matrix.isActivated);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  private applyLoadedMatrix(matrix: RoutePricingMatrixDto): void {
    this.matrixData.set(matrix);
    this.localFares.set([...(matrix.fares ?? [])]);
    this.hasUnsavedChanges.set(false);
    this.selectedClasses.set(
      matrix.enabledClasses?.length ? [...matrix.enabledClasses] : [FareClass.Standard],
    );
    this.classRates.set({
      [FareClass.Standard]: matrix.standardRatePerKm ?? 1.0,
      [FareClass.FirstClass]: matrix.firstClassRatePerKm ?? 1.4,
      [FareClass.Vip]: matrix.vipRatePerKm ?? 1.8,
    });
  }

  startNewWizard(): void {
    this.wizardMode.set(true);
    this.wizardStep.set(0);
    this.cdr.markForCheck();
  }

  switchToActivatedView(): void {
    if (this.matrixData()?.isActivated) {
      this.wizardMode.set(false);
      this.cdr.markForCheck();
    }
  }

  updateRate(fc: FareClass, rate: number | null): void {
    const safe = Math.min(10, Math.max(0.1, Number(rate ?? 1)));
    this.classRates.update(curr => ({ ...curr, [fc]: safe }));
  }

  onSelectedClassesChange(classes: FareClass[]): void {
    this.selectedClasses.set(classes ?? []);
  }

  autoGenerateFares(): void {
    const routeId = this.selectedRouteId();
    const classes = this.selectedClasses();
    if (!routeId || classes.length === 0) {
      this.message.warning(this.localization.instant('Pricing::Wizard:WarnSelectRouteAndClass'));
      return;
    }

    const rates = this.classRates();
    const payload: ClassRateInputDto[] = classes.map(fc => ({
      fareClass: fc,
      pricePerKm: rates[fc] ?? this.fareClassMeta[fc].defaultRate,
    }));

    this.saving.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .autoGenerate({
        routeId,
        classes: payload,
        activate: false,
      })
      .subscribe({
        next: matrix => {
          this.applyLoadedMatrix(matrix);
          this.saving.set(false);
          this.message.success(
            this.localization.instant('Pricing::Wizard:SuccessGenerated', `${matrix.fares.length}`),
          );
          this.refreshRoutesLookup();
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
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

  saveAndActivate(): void {
    this.persistMatrix(true);
  }

  saveActivatedChanges(): void {
    this.persistMatrix(false);
  }

  private persistMatrix(activate: boolean): void {
    const routeId = this.selectedRouteId();
    if (!routeId) return;

    const rates = this.classRates();
    this.saving.set(true);
    this.cdr.markForCheck();

    this.routePricingService
      .saveMatrix({
        routeId,
        enabledClasses:
          this.selectedClasses().length > 0 ? this.selectedClasses() : [FareClass.Standard],
        standardRatePerKm: rates[FareClass.Standard],
        firstClassRatePerKm: rates[FareClass.FirstClass],
        vipRatePerKm: rates[FareClass.Vip],
        fares: this.localFares().map(f => ({
          fromStationId: f.fromStationId,
          toStationId: f.toStationId,
          fareClass: f.fareClass,
          basePrice: f.basePrice,
        })),
        activate,
      })
      .subscribe({
        next: matrix => {
          this.applyLoadedMatrix(matrix);
          this.saving.set(false);
          if (activate) {
            this.wizardMode.set(false);
            this.message.success(this.localization.instant('Pricing::Wizard:SuccessActivated'));
          } else {
            this.message.success(this.localization.instant('Pricing::Wizard:SuccessSaved'));
          }
          this.refreshRoutesLookup();
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  private refreshRoutesLookup(): void {
    this.routePricingService.getRoutesLookup().subscribe({
      next: routes => {
        this.routesLookup.set(routes ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  // Quick Seasonal Factors Modal
  openSeasonsModal(): void {
    this.quickSeasonName.set('');
    this.quickSeasonMultiplier.set(1.15);
    this.quickSeasonStartTime.set('');
    this.quickSeasonEndTime.set('');
    this.isSeasonsModalOpen.set(true);
    this.seasonalFactorService.getList().subscribe({
      next: list => {
        this.seasons.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  closeSeasonsModal(): void {
    this.isSeasonsModalOpen.set(false);
    this.loadSeasons();
  }

  addQuickSeason(): void {
    const label = this.quickSeasonName().trim();
    if (!label) {
      this.message.warning(this.localization.instant('Pricing::Wizard:WarnEnterSeasonName'));
      return;
    }

    this.seasonSaving.set(true);
    this.cdr.markForCheck();

    this.seasonalFactorService
      .create({
        label,
        icon: '☀️',
        multiplier: this.quickSeasonMultiplier(),
        startTime: this.quickSeasonStartTime().trim() || undefined,
        endTime: this.quickSeasonEndTime().trim() || undefined,
        isActive: true,
      })
      .subscribe({
        next: created => {
          this.seasons.update(list => [...list, created]);
          this.quickSeasonName.set('');
          this.quickSeasonMultiplier.set(1.15);
          this.quickSeasonStartTime.set('');
          this.quickSeasonEndTime.set('');
          this.seasonSaving.set(false);
          this.message.success(this.localization.instant('Pricing::Wizard:SuccessSeasonAdded'));
          this.cdr.markForCheck();
        },
        error: () => {
          this.seasonSaving.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  deleteQuickSeason(id: string): void {
    this.seasonalFactorService.delete(id).subscribe({
      next: () => {
        this.seasons.update(list => list.filter(s => s.id !== id));
        this.message.success(this.localization.instant('Pricing::Wizard:SuccessSeasonDeleted'));
        this.cdr.markForCheck();
      },
    });
  }

  getStationTagColor(index: number): string {
    return this.stationColors[index % this.stationColors.length];
  }
}
