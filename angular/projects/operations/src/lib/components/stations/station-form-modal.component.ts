import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  effect,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LocalizationPipe, LocalizationService } from '@abp/ng.core';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import {
  CreateUpdateStationDto,
  StationDto,
  StationCountryLookupDto,
  StationCityLookupDto,
} from '../../models/operations.model';
import { StationService } from '../../services/station.service';

@Component({
  selector: 'lib-station-form-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    LocalizationPipe,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzSelectModule,
    NzSwitchModule,
  ],
  templateUrl: './station-form-modal.component.html',
})
export class StationFormModalComponent {
  private readonly stationService = inject(StationService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly station = input<StationDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<StationDto>();

  readonly saving = signal(false);
  readonly countries = signal<StationCountryLookupDto[]>([]);
  readonly cities = signal<StationCityLookupDto[]>([]);
  readonly loadingCountries = signal(false);
  readonly loadingCities = signal(false);

  form = this.fb.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(32)]],
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    countryId: ['', [Validators.required]],
    cityId: ['', [Validators.required]],
    isActive: [true],
  });

  constructor() {
    effect(() => {
      if (this.visible()) {
        this.loadCountries();
        const current = this.station();
        if (current) {
          this.form.reset({
            code: current.code,
            name: current.name,
            foreignName: current.foreignName || '',
            countryId: current.countryId || '',
            cityId: current.cityId || '',
            isActive: current.isActive,
          });
          if (current.countryId) {
            this.loadCities(current.countryId);
          }
        } else {
          this.form.reset({
            code: '',
            name: '',
            foreignName: '',
            countryId: '',
            cityId: '',
            isActive: true,
          });
        }
        this.cdr.markForCheck();
      }
    });
  }

  loadCountries(): void {
    this.loadingCountries.set(true);
    this.stationService.getCountriesLookup().subscribe({
      next: data => {
        this.countries.set(data);
        this.loadingCountries.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingCountries.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  loadCities(countryId: string): void {
    this.loadingCities.set(true);
    this.stationService.getCitiesLookup(countryId).subscribe({
      next: data => {
        this.cities.set(data);
        this.loadingCities.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingCities.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  onCountryChange(countryId: string): void {
    this.form.patchValue({ cityId: '' });
    if (countryId) {
      this.loadCities(countryId);
    } else {
      this.cities.set([]);
      this.cdr.markForCheck();
    }
  }

  close(): void {
    this.visibleChange.emit(false);
  }

  save(): void {
    if (this.form.invalid) {
      Object.values(this.form.controls).forEach(control => {
        control.markAsDirty();
        control.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    const raw = this.form.getRawValue();
    const payload: CreateUpdateStationDto = {
      code: raw.code.trim().toUpperCase(),
      name: raw.name.trim(),
      foreignName: raw.foreignName.trim() || undefined,
      countryId: raw.countryId,
      cityId: raw.cityId,
      isActive: raw.isActive,
    };

    this.saving.set(true);
    this.cdr.markForCheck();

    const editing = this.station();
    const request$ = editing
      ? this.stationService.update(editing.id, payload)
      : this.stationService.create(payload);

    request$.subscribe({
      next: result => {
        this.saving.set(false);
        this.message.success(
          this.localization.instant(
            editing ? 'Operations::StationUpdated' : 'Operations::StationCreated',
          ),
        );
        this.saved.emit(result);
        this.visibleChange.emit(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.saving.set(false);
        this.cdr.markForCheck();
      },
    });
  }
}
