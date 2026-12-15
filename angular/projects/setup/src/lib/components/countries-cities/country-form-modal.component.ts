import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  effect,
  inject,
  input,
  output,
  signal,
  untracked,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LocalizationPipe, LocalizationService } from '@abp/ng.core';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { CountryDto, CurrencyLookupDto, UpsertCountryDto } from '../../models/setup.model';
import { CurrencyService } from '../../services/currency.service';
import { GeoSetupService } from '../../services/geo-setup.service';

@Component({
  selector: 'lib-country-form-modal',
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
  templateUrl: './country-form-modal.component.html',
})
export class CountryFormModalComponent {
  private readonly geoSetupService = inject(GeoSetupService);
  private readonly currencyService = inject(CurrencyService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<CountryDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<void>();

  readonly isSaving = signal<boolean>(false);
  readonly currencies = signal<CurrencyLookupDto[]>([]);
  private currenciesLoaded = false;

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    standardCode: ['', [Validators.required, Validators.maxLength(8)]],
    code: ['', [Validators.required, Validators.maxLength(32)]],
    phoneCode: ['', [Validators.required, Validators.maxLength(8)]],
    currencyId: this.fb.control<string | null>(null),
    nationality: ['', [Validators.maxLength(64)]],
    foreignNationality: ['', [Validators.maxLength(64)]],
    isActive: [true],
  });

  constructor() {
    effect(() => {
      const isVisible = this.visible();
      const item = this.editingItem();
      if (!isVisible) {
        return;
      }

      untracked(() => {
        this.form.reset({
          name: item?.name ?? '',
          foreignName: item?.foreignName ?? '',
          standardCode: item?.standardCode ?? '',
          code: item?.code ?? '',
          phoneCode: item?.phoneCode ?? '',
          currencyId: item?.currencyId ?? null,
          nationality: item?.nationality ?? '',
          foreignNationality: item?.foreignNationality ?? '',
          isActive: item?.isActive ?? true,
        });
        this.loadCurrencies();
        this.cdr.markForCheck();
      });
    });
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
    const editingItem = this.editingItem();
    const payload: UpsertCountryDto = {
      id: editingItem?.id,
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      standardCode: raw.standardCode.trim().toUpperCase(),
      code: raw.code.trim().toUpperCase(),
      phoneCode: raw.phoneCode.trim(),
      currencyId: raw.currencyId || undefined,
      nationality: raw.nationality?.trim() || undefined,
      foreignNationality: raw.foreignNationality?.trim() || undefined,
      isActive: raw.isActive,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.geoSetupService.saveCountriesBatch([payload]).subscribe({
      next: () => {
        this.isSaving.set(false);
        this.visibleChange.emit(false);
        this.message.success(
          this.localization.instant(
            editingItem ? '::Setup:UpdatedSuccessfully' : '::Setup:CreatedSuccessfully',
          ),
        );
        this.saved.emit();
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  private loadCurrencies(): void {
    if (this.currenciesLoaded) {
      return;
    }
    this.currenciesLoaded = true;
    this.currencyService.getLookup().subscribe({
      next: result => {
        this.currencies.set(result.items ?? []);
        this.cdr.markForCheck();
      },
      error: () => {
        this.currenciesLoaded = false;
      },
    });
  }
}
