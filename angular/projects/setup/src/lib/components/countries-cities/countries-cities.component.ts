import { DecimalPipe } from '@angular/common';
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
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { CityDto, CountryDto } from '../../models/setup.model';
import { GeoSetupService } from '../../services/geo-setup.service';
import { CityFormModalComponent } from './city-form-modal.component';
import { CountryFormModalComponent } from './country-form-modal.component';

@Component({
  selector: 'lib-countries-cities',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzIconModule,
    NzTooltipModule,
    NzPopconfirmModule,
    NzSelectModule,
    NzInputModule,
    NzTabsModule,
    CountryFormModalComponent,
    CityFormModalComponent,
  ],
  templateUrl: './countries-cities.component.html',
})
export class CountriesCitiesComponent implements OnInit {
  private readonly geoSetupService = inject(GeoSetupService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly countries = signal<CountryDto[]>([]);
  readonly countriesTotalCount = signal(0);
  readonly countriesLoading = signal(false);
  readonly countriesPageIndex = signal(1);
  readonly countriesPageSize = signal(10);
  readonly countriesSorting = signal<string | undefined>(undefined);
  readonly countriesFilter = signal('');

  readonly cities = signal<CityDto[]>([]);
  readonly citiesTotalCount = signal(0);
  readonly citiesLoading = signal(false);
  readonly citiesPageIndex = signal(1);
  readonly citiesPageSize = signal(10);
  readonly citiesSorting = signal<string | undefined>(undefined);
  readonly citiesFilter = signal('');
  readonly selectedCountryId = signal<string | undefined>(undefined);

  readonly isCountryModalOpen = signal(false);
  readonly editingCountry = signal<CountryDto | null>(null);
  readonly isCityModalOpen = signal(false);
  readonly editingCity = signal<CityDto | null>(null);

  ngOnInit(): void {
    this.loadCountries();
    this.loadCities();
  }

  onCountriesQueryParamsChange(params: NzTableQueryParams): void {
    this.countriesPageIndex.set(params.pageIndex);
    this.countriesPageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    this.countriesSorting.set(
      activeSort
        ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
        : undefined,
    );
    this.loadCountries();
  }

  onCitiesQueryParamsChange(params: NzTableQueryParams): void {
    this.citiesPageIndex.set(params.pageIndex);
    this.citiesPageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    this.citiesSorting.set(
      activeSort
        ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
        : undefined,
    );
    this.loadCities();
  }

  onCountriesSearchChange(value: string): void {
    this.countriesFilter.set(value);
    this.countriesPageIndex.set(1);
    this.loadCountries();
  }

  onCitiesSearchChange(value: string): void {
    this.citiesFilter.set(value);
    this.citiesPageIndex.set(1);
    this.loadCities();
  }

  onCountryFilterChange(value: string | null | undefined): void {
    this.selectedCountryId.set(value ?? undefined);
    this.citiesPageIndex.set(1);
    this.loadCities();
  }

  loadCountries(): void {
    this.countriesLoading.set(true);
    this.cdr.markForCheck();

    this.geoSetupService
      .getCountries({
        filter: this.countriesFilter().trim() || undefined,
        sorting: this.countriesSorting(),
        skipCount: (this.countriesPageIndex() - 1) * this.countriesPageSize(),
        maxResultCount: this.countriesPageSize(),
      })
      .subscribe({
        next: result => {
          this.countries.set(result.items ?? []);
          this.countriesTotalCount.set(result.totalCount ?? 0);
          this.countriesLoading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.countriesLoading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  loadCities(): void {
    this.citiesLoading.set(true);
    this.cdr.markForCheck();

    this.geoSetupService
      .getCities({
        countryId: this.selectedCountryId(),
        filter: this.citiesFilter().trim() || undefined,
        sorting: this.citiesSorting(),
        skipCount: (this.citiesPageIndex() - 1) * this.citiesPageSize(),
        maxResultCount: this.citiesPageSize(),
      })
      .subscribe({
        next: result => {
          this.cities.set(result.items ?? []);
          this.citiesTotalCount.set(result.totalCount ?? 0);
          this.citiesLoading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.citiesLoading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openCreateCountryModal(): void {
    this.editingCountry.set(null);
    this.isCountryModalOpen.set(true);
  }

  openEditCountryModal(item: CountryDto): void {
    this.editingCountry.set(item);
    this.isCountryModalOpen.set(true);
  }

  onCountryModalSaved(): void {
    this.loadCountries();
    this.loadCities();
  }

  openCreateCityModal(): void {
    this.editingCity.set(null);
    this.isCityModalOpen.set(true);
  }

  openEditCityModal(item: CityDto): void {
    this.editingCity.set(item);
    this.isCityModalOpen.set(true);
  }

  onCityModalSaved(): void {
    this.loadCities();
  }

  loadCountriesCatalog(): void {
    this.geoSetupService.getStandardCountriesCatalog().subscribe({
      next: items => {
        this.message.success(
          this.localization.instant('::Setup:CatalogLoaded', items.length.toString()),
        );
      },
    });
  }

  loadCitiesCatalog(): void {
    const country = this.countries().find(x => x.id === this.selectedCountryId());
    this.geoSetupService.getStandardCitiesCatalog(country?.standardCode).subscribe({
      next: items => {
        this.message.success(
          this.localization.instant('::Setup:CatalogLoaded', items.length.toString()),
        );
      },
    });
  }

  deleteCountry(item: CountryDto): void {
    this.geoSetupService.deleteCountry(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:DeletedSuccessfully'));
        this.loadCountries();
        this.loadCities();
      },
    });
  }

  deleteCity(item: CityDto): void {
    this.geoSetupService.deleteCity(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:DeletedSuccessfully'));
        this.loadCities();
      },
    });
  }
}
