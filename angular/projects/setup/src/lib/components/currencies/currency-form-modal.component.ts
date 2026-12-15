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
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { CurrencyDto, UpsertCurrencyDto } from '../../models/setup.model';
import { CurrencyService } from '../../services/currency.service';

@Component({
  selector: 'lib-currency-form-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    LocalizationPipe,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSwitchModule,
  ],
  templateUrl: './currency-form-modal.component.html',
})
export class CurrencyFormModalComponent {
  private readonly currencyService = inject(CurrencyService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<CurrencyDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<void>();

  readonly isSaving = signal<boolean>(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    standardCode: ['', [Validators.required, Validators.maxLength(8)]],
    code: ['', [Validators.required, Validators.maxLength(32)]],
    subunitName: ['', [Validators.maxLength(64)]],
    foreignSubunitName: ['', [Validators.maxLength(64)]],
    exchangeRate: [1, [Validators.required, Validators.min(0)]],
    maxExchangeRate: [0, [Validators.required, Validators.min(0)]],
    minExchangeRate: [0, [Validators.required, Validators.min(0)]],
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
          subunitName: item?.subunitName ?? '',
          foreignSubunitName: item?.foreignSubunitName ?? '',
          exchangeRate: item?.exchangeRate ?? 1,
          maxExchangeRate: item?.maxExchangeRate ?? 0,
          minExchangeRate: item?.minExchangeRate ?? 0,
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
    const payload: UpsertCurrencyDto = {
      id: editingItem?.id,
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      standardCode: raw.standardCode.trim().toUpperCase(),
      code: raw.code.trim(),
      subunitName: raw.subunitName?.trim() || undefined,
      foreignSubunitName: raw.foreignSubunitName?.trim() || undefined,
      exchangeRate: raw.exchangeRate,
      maxExchangeRate: raw.maxExchangeRate,
      minExchangeRate: raw.minExchangeRate,
      isActive: raw.isActive,
    };

    this.isSaving.set(true);
    this.cdr.markForCheck();

    this.currencyService.saveBatch([payload]).subscribe({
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
