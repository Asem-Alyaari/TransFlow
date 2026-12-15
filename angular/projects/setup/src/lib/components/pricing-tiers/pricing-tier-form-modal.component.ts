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
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import {
  CreatePricingTierDto,
  PricingTierDto,
  UpdatePricingTierDto,
} from '../../models/setup.model';
import { PricingTierService } from '../../services/pricing-tier.service';

@Component({
  selector: 'lib-pricing-tier-form-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    LocalizationPipe,
    NzModalModule,
    NzFormModule,
    NzInputModule,
    NzSwitchModule,
  ],
  templateUrl: './pricing-tier-form-modal.component.html',
})
export class PricingTierFormModalComponent {
  private readonly pricingTierService = inject(PricingTierService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<PricingTierDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<PricingTierDto>();

  readonly isSaving = signal<boolean>(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    isCurrent: [false],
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
          isCurrent: item?.isCurrent ?? false,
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
    const request$ = editingItem
      ? this.pricingTierService.update(editingItem.id, {
          name: raw.name.trim(),
          foreignName: raw.foreignName?.trim() || undefined,
        } satisfies UpdatePricingTierDto)
      : this.pricingTierService.create({
          name: raw.name.trim(),
          foreignName: raw.foreignName?.trim() || undefined,
          isCurrent: raw.isCurrent,
          isActive: raw.isActive,
        } satisfies CreatePricingTierDto);

    this.isSaving.set(true);
    this.cdr.markForCheck();

    request$.subscribe({
      next: result => {
        this.isSaving.set(false);
        this.visibleChange.emit(false);
        this.message.success(
          this.localization.instant(
            editingItem ? '::Setup:UpdatedSuccessfully' : '::Setup:CreatedSuccessfully',
          ),
        );
        this.saved.emit(result);
        this.cdr.markForCheck();
      },
      error: () => {
        this.isSaving.set(false);
        this.cdr.markForCheck();
      },
    });
  }
}
