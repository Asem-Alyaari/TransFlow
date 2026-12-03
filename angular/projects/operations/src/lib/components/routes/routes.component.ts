import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzEmptyModule } from 'ng-zorro-antd/empty';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStepsModule } from 'ng-zorro-antd/steps';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  CreateUpdateRouteDto,
  CreateUpdateRouteStopDto,
  RouteCardDto,
  RouteDetailDto,
  StationDto,
  StationLookupDto,
} from '../../models/operations.model';
import { RouteService } from '../../services/route.service';
import { StationFormModalComponent } from '../stations/station-form-modal.component';

@Component({
  selector: 'lib-routes',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    ReactiveFormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzButtonModule,
    NzTagModule,
    NzModalModule,
    NzDrawerModule,
    NzStepsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzSwitchModule,
    NzIconModule,
    NzSpinModule,
    NzEmptyModule,
    StationFormModalComponent,
  ],
  templateUrl: './routes.component.html',
})
export class RoutesComponent implements OnInit {
  private readonly routeService = inject(RouteService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  get drawerPlacement(): 'left' | 'right' {
    return this.localization.currentLang?.startsWith('ar') ? 'left' : 'right';
  }

  readonly routes = signal<RouteCardDto[]>([]);
  readonly stations = signal<StationLookupDto[]>([]);
  readonly loading = signal(false);
  readonly filter = signal('');

  // Drawer state
  readonly isDrawerOpen = signal(false);
  readonly loadingDetail = signal(false);
  readonly selectedRoute = signal<RouteDetailDto | null>(null);
  readonly togglingActive = signal(false);

  // Wizard Modal state
  readonly isWizardOpen = signal(false);
  readonly wizardStep = signal(0);
  readonly isSaving = signal(false);
  readonly wizardStops = signal<CreateUpdateRouteStopDto[]>([]);

  // Quick-Add Station Modal inside RouteWizard
  readonly isQuickStationModalOpen = signal(false);
  readonly quickAddStopIndex = signal<number | null>(null);

  basicForm = this.fb.nonNullable.group({
    shortName: ['', [Validators.required, Validators.maxLength(32)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    totalDistanceKm: [200, [Validators.required, Validators.min(1)]],
    estimatedDurationMinutes: [180, [Validators.required, Validators.min(1)]],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadRoutes();
    this.loadStations();
  }

  loadRoutes(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.routeService
      .getList({
        filter: this.filter().trim() || undefined,
        skipCount: 0,
        maxResultCount: 100,
      })
      .subscribe({
        next: res => {
          this.routes.set(res.items ?? []);
          this.loading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  loadStations(): void {
    this.routeService.getStationsLookup().subscribe({
      next: items => {
        this.stations.set(items ?? []);
        this.cdr.markForCheck();
      },
    });
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.loadRoutes();
  }

  openRouteDetails(card: RouteCardDto): void {
    this.isDrawerOpen.set(true);
    this.loadingDetail.set(true);
    this.selectedRoute.set(null);
    this.cdr.markForCheck();

    this.routeService.get(card.id).subscribe({
      next: detail => {
        this.selectedRoute.set(detail);
        this.loadingDetail.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingDetail.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  closeDrawer(): void {
    this.isDrawerOpen.set(false);
    this.cdr.markForCheck();
  }

  toggleRouteActive(route: RouteDetailDto): void {
    this.togglingActive.set(true);
    this.cdr.markForCheck();

    this.routeService.toggleActive(route.id).subscribe({
      next: updated => {
        this.selectedRoute.set(updated);
        this.togglingActive.set(false);
        this.message.success(
          this.localization.instant(
            updated.isActive ? 'Operations::Routes:ActivatedSuccess' : 'Operations::Routes:DeactivatedSuccess',
          ),
        );
        this.loadRoutes();
        this.cdr.markForCheck();
      },
      error: () => {
        this.togglingActive.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  // Wizard actions
  openWizard(): void {
    this.wizardStep.set(0);
    this.basicForm.reset({
      shortName: '',
      name: '',
      totalDistanceKm: 200,
      estimatedDurationMinutes: 180,
      isActive: true,
    });

    const availableStations = this.stations();
    const initialStops: CreateUpdateRouteStopDto[] = [
      {
        stationId: availableStations[0]?.id ?? '',
        stopOrder: 1,
        allowPickup: true,
        allowDropoff: false,
        distanceFromOriginKm: 0,
        arrivalOffsetMinutes: 0,
        departureOffsetMinutes: 0,
      },
      {
        stationId: availableStations[1]?.id ?? '',
        stopOrder: 2,
        allowPickup: false,
        allowDropoff: true,
        distanceFromOriginKm: 200,
        arrivalOffsetMinutes: 180,
        departureOffsetMinutes: 180,
      },
    ];
    this.wizardStops.set(initialStops);
    this.isWizardOpen.set(true);
    this.cdr.markForCheck();
  }

  closeWizard(): void {
    this.isWizardOpen.set(false);
    this.cdr.markForCheck();
  }

  nextWizardStep(): void {
    if (this.wizardStep() === 0) {
      if (this.basicForm.invalid) {
        Object.values(this.basicForm.controls).forEach(c => {
          c.markAsDirty();
          c.updateValueAndValidity();
        });
        return;
      }
      this.wizardStep.set(1);
    } else if (this.wizardStep() === 1) {
      const stops = this.wizardStops();
      if (stops.length < 2) {
        this.message.warning(this.localization.instant('Operations::Routes:MinStopsWarning'));
        return;
      }
      if (stops.some(s => !s.stationId)) {
        this.message.warning(
          this.localization.instant('Operations::Routes:SelectAllStationsWarning'),
        );
        return;
      }
      this.wizardStep.set(2);
    }
    this.cdr.markForCheck();
  }

  prevWizardStep(): void {
    if (this.wizardStep() > 0) {
      this.wizardStep.update(s => s - 1);
      this.cdr.markForCheck();
    }
  }

  addStopRow(): void {
    const current = [...this.wizardStops()];
    const nextOrder = current.length + 1;
    current.push({
      stationId: '',
      stopOrder: nextOrder,
      allowPickup: true,
      allowDropoff: true,
      distanceFromOriginKm: (current[current.length - 1]?.distanceFromOriginKm ?? 0) + 50,
      arrivalOffsetMinutes: (current[current.length - 1]?.arrivalOffsetMinutes ?? 0) + 45,
      departureOffsetMinutes: (current[current.length - 1]?.departureOffsetMinutes ?? 0) + 50,
    });
    this.wizardStops.set(current);
    this.cdr.markForCheck();
  }

  removeStopRow(index: number): void {
    const current = this.wizardStops().filter((_, i) => i !== index);
    const reordered = current.map((stop, idx) => ({ ...stop, stopOrder: idx + 1 }));
    this.wizardStops.set(reordered);
    this.cdr.markForCheck();
  }

  updateStopField<K extends keyof CreateUpdateRouteStopDto>(
    index: number,
    field: K,
    value: CreateUpdateRouteStopDto[K],
  ): void {
    const current = this.wizardStops().map((stop, idx) =>
      idx === index ? { ...stop, [field]: value } : stop,
    );
    this.wizardStops.set(current);
  }

  submitWizard(): void {
    const basic = this.basicForm.getRawValue();
    const stops = this.wizardStops().map((s, idx) => ({ ...s, stopOrder: idx + 1 }));

    const payload: CreateUpdateRouteDto = {
      shortName: basic.shortName,
      name: basic.name,
      totalDistanceKm: basic.totalDistanceKm,
      estimatedDurationMinutes: basic.estimatedDurationMinutes,
      isActive: basic.isActive,
      stops,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.routeService.create(payload).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.isWizardOpen.set(false);
        this.message.success(this.localization.instant('Operations::Routes:CreatedSuccess'));
        this.loadRoutes();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  getStationLabel(stationId: string): string {
    const st = this.stations().find(s => s.id === stationId);
    return st ? `${st.name} (${st.city})` : this.localization.instant('Operations::NotSpecified');
  }

  openQuickAddStation(stopIndex: number): void {
    this.quickAddStopIndex.set(stopIndex);
    this.isQuickStationModalOpen.set(true);
  }

  onQuickStationCreated(created: StationDto): void {
    const targetIdx = this.quickAddStopIndex();
    this.loadStations();

    if (created.isActive) {
      this.stations.update(list =>
        list.some(s => s.id === created.id)
          ? list
          : [
              ...list,
              {
                id: created.id,
                code: created.code,
                name: created.name,
                city: created.city,
              },
            ],
      );

      if (targetIdx !== null && targetIdx >= 0 && targetIdx < this.wizardStops().length) {
        this.updateStopField(targetIdx, 'stationId', created.id);
      }
    } else {
      this.message.info(this.localization.instant('Operations::Routes:InactiveStationInfo'));
    }

    this.quickAddStopIndex.set(null);
    this.cdr.markForCheck();
  }
}
