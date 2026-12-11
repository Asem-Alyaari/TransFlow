import {
  ConfigStateService,
  LocalizationPipe,
  LocalizationService,
  PermissionDirective,
  PermissionService,
} from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStatisticModule } from 'ng-zorro-antd/statistic';
import { OperatorDashboardDto } from '../operator-dashboard/models/operator-dashboard.model';
import { OperatorDashboardService } from '../operator-dashboard/services/operator-dashboard.service';

export interface HomeLauncherItem {
  titleKey: string;
  descriptionKey: string;
  route: string;
  icon: string;
  accentClass: string;
  permission: string;
}

export interface HomeLauncherCategory {
  titleKey: string;
  items: HomeLauncherItem[];
}

const LAUNCHER_CATEGORIES: HomeLauncherCategory[] = [
  {
    titleKey: '::Home:CategoryOperations',
    items: [
      {
        titleKey: '::Home:ModuleStations',
        descriptionKey: '::Home:ModuleStationsDesc',
        route: '/operator/stations',
        icon: 'environment',
        accentClass: 'bg-blue-50 text-blue-600',
        permission: 'Operations.Stations',
      },
      {
        titleKey: '::Home:ModuleRoutes',
        descriptionKey: '::Home:ModuleRoutesDesc',
        route: '/operator/routes',
        icon: 'swap',
        accentClass: 'bg-indigo-50 text-indigo-600',
        permission: 'Operations.Routes',
      },
      {
        titleKey: '::Home:ModuleTrips',
        descriptionKey: '::Home:ModuleTripsDesc',
        route: '/operator/trips',
        icon: 'calendar',
        accentClass: 'bg-cyan-50 text-cyan-600',
        permission: 'Operations.Trips',
      },
      {
        titleKey: '::Home:ModuleDispatch',
        descriptionKey: '::Home:ModuleDispatchDesc',
        route: '/operator/dispatch',
        icon: 'play-circle',
        accentClass: 'bg-emerald-50 text-emerald-600',
        permission: 'Operations.Dispatch',
      },
      {
        titleKey: '::Home:ModuleManifest',
        descriptionKey: '::Home:ModuleManifestDesc',
        route: '/operator/manifest',
        icon: 'file-text',
        accentClass: 'bg-slate-100 text-slate-700',
        permission: 'Operations.Manifest',
      },
    ],
  },
  {
    titleKey: '::Home:CategorySales',
    items: [
      {
        titleKey: '::Home:ModulePos',
        descriptionKey: '::Home:ModulePosDesc',
        route: '/operator/pos',
        icon: 'shopping-cart',
        accentClass: 'bg-emerald-50 text-emerald-700',
        permission: 'Bookings.Pos',
      },
      {
        titleKey: '::Home:ModuleBookings',
        descriptionKey: '::Home:ModuleBookingsDesc',
        route: '/operator/bookings',
        icon: 'credit-card',
        accentClass: 'bg-blue-50 text-blue-600',
        permission: 'Bookings.Tickets',
      },
      {
        titleKey: '::Home:ModuleQuotes',
        descriptionKey: '::Home:ModuleQuotesDesc',
        route: '/operator/quotes',
        icon: 'clock-circle',
        accentClass: 'bg-amber-50 text-amber-700',
        permission: 'Bookings.Quotes',
      },
    ],
  },
  {
    titleKey: '::Home:CategoryFleetPricing',
    items: [
      {
        titleKey: '::Home:ModuleVehicleTypes',
        descriptionKey: '::Home:ModuleVehicleTypesDesc',
        route: '/operator/fleet/vehicle-types',
        icon: 'tags',
        accentClass: 'bg-cyan-50 text-cyan-600',
        permission: 'Fleet.VehicleTypes',
      },
      {
        titleKey: '::Home:ModuleVehicleServices',
        descriptionKey: '::Home:ModuleVehicleServicesDesc',
        route: '/operator/fleet/vehicle-services',
        icon: 'appstore',
        accentClass: 'bg-emerald-50 text-emerald-600',
        permission: 'Fleet.VehicleServices',
      },
      {
        titleKey: '::Home:ModuleVehicleGroups',
        descriptionKey: '::Home:ModuleVehicleGroupsDesc',
        route: '/operator/fleet/vehicle-groups',
        icon: 'unordered-list',
        accentClass: 'bg-indigo-50 text-indigo-600',
        permission: 'Fleet.VehicleGroups',
      },
      {
        titleKey: '::Home:ModuleFleet',
        descriptionKey: '::Home:ModuleFleetDesc',
        route: '/operator/fleet',
        icon: 'car',
        accentClass: 'bg-sky-50 text-sky-600',
        permission: 'Fleet.Vehicles',
      },
      {
        titleKey: '::Home:ModuleDrivers',
        descriptionKey: '::Home:ModuleDriversDesc',
        route: '/operator/drivers',
        icon: 'team',
        accentClass: 'bg-teal-50 text-teal-600',
        permission: 'Fleet.Drivers',
      },
      {
        titleKey: '::Home:ModulePricing',
        descriptionKey: '::Home:ModulePricingDesc',
        route: '/operator/pricing',
        icon: 'dollar',
        accentClass: 'bg-violet-50 text-violet-600',
        permission: 'Pricing.Matrix',
      },
      {
        titleKey: '::Home:ModulePricingMatrix',
        descriptionKey: '::Home:ModulePricingMatrixDesc',
        route: '/operator/pricing-matrix',
        icon: 'dashboard',
        accentClass: 'bg-purple-50 text-purple-600',
        permission: 'Pricing.Matrix',
      },
      {
        titleKey: '::Home:ModuleRefundPolicies',
        descriptionKey: '::Home:ModuleRefundPoliciesDesc',
        route: '/operator/refund-policies',
        icon: 'safety-certificate',
        accentClass: 'bg-rose-50 text-rose-600',
        permission: 'Pricing.RefundPolicies',
      },
    ],
  },
  {
    titleKey: '::Home:CategoryCargo',
    items: [
      {
        titleKey: '::Home:ModuleCargoNew',
        descriptionKey: '::Home:ModuleCargoNewDesc',
        route: '/operator/cargo/new',
        icon: 'inbox',
        accentClass: 'bg-blue-50 text-blue-600',
        permission: 'Cargo.Parcels.Create',
      },
      {
        titleKey: '::Home:ModuleCargoParcels',
        descriptionKey: '::Home:ModuleCargoParcelsDesc',
        route: '/operator/cargo/parcels',
        icon: 'truck',
        accentClass: 'bg-emerald-50 text-emerald-600',
        permission: 'Cargo.Parcels',
      },
      {
        titleKey: '::Home:ModuleCargoManifest',
        descriptionKey: '::Home:ModuleCargoManifestDesc',
        route: '/operator/cargo/manifest',
        icon: 'container',
        accentClass: 'bg-indigo-50 text-indigo-600',
        permission: 'Cargo.Manifest',
      },
      {
        titleKey: '::Home:ModuleCargoBaggage',
        descriptionKey: '::Home:ModuleCargoBaggageDesc',
        route: '/operator/cargo/baggage',
        icon: 'tag',
        accentClass: 'bg-amber-50 text-amber-600',
        permission: 'Cargo.Baggage',
      },
      {
        titleKey: '::Home:ModuleCargoTariffs',
        descriptionKey: '::Home:ModuleCargoTariffsDesc',
        route: '/operator/cargo/tariffs',
        icon: 'setting',
        accentClass: 'bg-violet-50 text-violet-600',
        permission: 'Cargo.Tariffs',
      },
    ],
  },
];

@Component({
  selector: 'app-home',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  imports: [
    CommonModule,
    RouterLink,
    LocalizationPipe,
    PermissionDirective,
    NzAlertModule,
    NzIconModule,
    NzSpinModule,
    NzStatisticModule,
  ],
})
export class HomeComponent implements OnInit {
  private readonly configState = inject(ConfigStateService);
  private readonly permissionService = inject(PermissionService);
  private readonly localizationService = inject(LocalizationService);
  private readonly dashboardService = inject(OperatorDashboardService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly currentUser = toSignal(this.configState.getOne$('currentUser'), {
    initialValue: this.configState.getOne('currentUser'),
  });

  readonly loadingSummary = signal<boolean>(false);
  readonly summaryError = signal<boolean>(false);
  readonly summaryData = signal<OperatorDashboardDto | null>(null);

  readonly hasDashboardPermission = computed(() => {
    this.currentUser();
    return this.permissionService.getGrantedPolicy('TransFlow.OperatorDashboard');
  });

  readonly userDisplayName = computed(() => {
    const user = this.currentUser();
    const fullName = [user?.name, user?.surName].filter(Boolean).join(' ').trim();
    return fullName || user?.userName || '';
  });

  readonly formattedTodayDate = computed(() => {
    const lang = this.localizationService.currentLang || 'ar';
    const locale = lang.startsWith('ar') ? 'ar-EG' : 'en-US';
    return new Intl.DateTimeFormat(locale, {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    }).format(new Date());
  });

  readonly visibleCategories = computed(() => {
    this.currentUser();
    return LAUNCHER_CATEGORIES.map(category => ({
      ...category,
      items: category.items.filter(item =>
        this.permissionService.getGrantedPolicy(item.permission),
      ),
    })).filter(category => category.items.length > 0);
  });

  ngOnInit(): void {
    if (this.hasDashboardPermission()) {
      this.loadSummary();
    }
  }

  loadSummary(): void {
    this.loadingSummary.set(true);
    this.summaryError.set(false);

    this.dashboardService
      .get(this.formatIsoDate(new Date()))
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: data => {
          this.summaryData.set(data);
          this.loadingSummary.set(false);
        },
        error: () => {
          this.summaryError.set(true);
          this.loadingSummary.set(false);
        },
      });
  }

  private formatIsoDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
