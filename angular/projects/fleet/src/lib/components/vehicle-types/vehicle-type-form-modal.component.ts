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
  CreateUpdateVehicleTypeDto,
  VehicleTypeDto,
} from '../../models/vehicle-type.model';
import { VehicleTypeService } from '../../services/vehicle-type.service';

@Component({
  selector: 'lib-vehicle-type-form-modal',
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
  templateUrl: './vehicle-type-form-modal.component.html',
})
export class VehicleTypeFormModalComponent {
  private readonly vehicleTypeService = inject(VehicleTypeService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<VehicleTypeDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<VehicleTypeDto>();

  readonly isSaving = signal<boolean>(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    description: ['', [Validators.maxLength(500)]],
    foreignDescription: ['', [Validators.maxLength(500)]],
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
        if (item) {
          this.form.reset({
            name: item.name ?? '',
            foreignName: item.foreignName ?? '',
            description: item.description ?? '',
            foreignDescription: item.foreignDescription ?? '',
            isActive: item.isActive ?? true,
          });
        } else {
          this.form.reset({
            name: '',
            foreignName: '',
            description: '',
            foreignDescription: '',
            isActive: true,
          });
        }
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
    const payload: CreateUpdateVehicleTypeDto = {
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      description: raw.description?.trim() || undefined,
      foreignDescription: raw.foreignDescription?.trim() || undefined,
      isActive: raw.isActive,
    };

    const editingId = this.editingItem()?.id;
    this.isSaving.set(true);
    this.cdr.markForCheck();

    const request$ = editingId
      ? this.vehicleTypeService.update(editingId, payload)
      : this.vehicleTypeService.create(payload);

    request$.subscribe({
      next: result => {
        this.isSaving.set(false);
        this.visibleChange.emit(false);
        this.message.success(
          this.localization.instant(
            editingId ? 'Fleet::UpdatedSuccessfully' : 'Fleet::CreatedSuccessfully',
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
