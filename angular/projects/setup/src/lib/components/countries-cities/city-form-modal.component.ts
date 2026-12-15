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
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { CityDto, CountryDto, UpsertCityDto } from '../../models/setup.model';
import { GeoSetupService } from '../../services/geo-setup.service';

@Component({
  selector: 'lib-city-form-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    LocalizationPipe,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzSwitchModule,
  ],
  templateUrl: './city-form-modal.component.html',
})
export class CityFormModalComponent {
  private readonly geoSetupService = inject(GeoSetupService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<CityDto | null>(null);
  readonly countries = input<CountryDto[]>([]);

  readonly visibleChange = output<boolean>();
  readonly saved = output<void>();

  readonly isSaving = signal<boolean>(false);

  readonly form = this.fb.nonNullable.group({
    countryId: ['', Validators.required],
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    standardCode: ['', [Validators.maxLength(8)]],
    code: ['', [Validators.required, Validators.maxLength(32)]],
    phoneAreaCode: ['', [Validators.maxLength(8)]],
    latitude: this.fb.control<number | null>(null, [Validators.min(-90), Validators.max(90)]),
    longitude: this.fb.control<number | null>(null, [Validators.min(-180), Validators.max(180)]),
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
          countryId: item?.countryId ?? '',
          name: item?.name ?? '',
          foreignName: item?.foreignName ?? '',
          standardCode: item?.standardCode ?? '',
          code: item?.code ?? '',
          phoneAreaCode: item?.phoneAreaCode ?? '',
          latitude: item?.latitude ?? null,
          longitude: item?.longitude ?? null,
          isActive: item?.isActive ?? true,
        });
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
    const payload: UpsertCityDto = {
      id: editingItem?.id,
      countryId: raw.countryId,
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      standardCode: raw.standardCode?.trim() || undefined,
      code: raw.code.trim().toUpperCase(),
      phoneAreaCode: raw.phoneAreaCode?.trim() || undefined,
      latitude: raw.latitude ?? undefined,
      longitude: raw.longitude ?? undefined,
      isActive: raw.isActive,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.geoSetupService.saveCitiesBatch([payload]).subscribe({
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
}
