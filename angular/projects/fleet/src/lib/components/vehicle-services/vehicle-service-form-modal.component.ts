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
import { NzDividerModule } from 'ng-zorro-antd/divider';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import {
  CreateUpdateVehicleServiceDto,
  VehicleServiceDto,
} from '../../models/vehicle-service.model';
import { VehicleServiceService } from '../../services/vehicle-service.service';

export interface ServiceIconOption {
  value: string;
  labelAr: string;
  labelEn: string;
}

export const VEHICLE_SERVICE_ICON_OPTIONS: ServiceIconOption[] = [
  { value: 'fas fa-wifi', labelAr: 'واي فاي', labelEn: 'Wi-Fi' },
  { value: 'fas fa-bolt', labelAr: 'شحن USB / كهرباء', labelEn: 'USB / Power' },
  { value: 'fas fa-snowflake', labelAr: 'تكييف مركزي', labelEn: 'Air Conditioning' },
  { value: 'fas fa-tv', labelAr: 'شاشات ترفيه', labelEn: 'Entertainment TV' },
  { value: 'fas fa-coffee', labelAr: 'مشروبات ومقهى', labelEn: 'Coffee & Drinks' },
  { value: 'fas fa-utensils', labelAr: 'وجبات خفيفة', labelEn: 'Snacks & Meals' },
  { value: 'fas fa-restroom', labelAr: 'دورة مياه (WC)', labelEn: 'Restroom' },
  { value: 'fas fa-suitcase-rolling', labelAr: 'مساحة أمتعة', labelEn: 'Luggage Space' },
  { value: 'fas fa-couch', labelAr: 'مقاعد VIP مريحة', labelEn: 'Reclining VIP Seat' },
  { value: 'fas fa-headphones', labelAr: 'سماعات صوتية', labelEn: 'Audio / Headphones' },
  { value: 'fas fa-wheelchair', labelAr: 'مجهز لذوي الهمم', labelEn: 'Wheelchair Access' },
  { value: 'fas fa-first-aid', labelAr: 'حقيبة إسعافات', labelEn: 'First Aid Kit' },
  { value: 'fas fa-shield-alt', labelAr: 'تأمين وأمان', labelEn: 'Safety & Security' },
  { value: 'fas fa-map-marked-alt', labelAr: 'تتبع GPS', labelEn: 'GPS Tracking' },
  { value: 'fas fa-tint', labelAr: 'مياه شرب', labelEn: 'Drinking Water' },
  { value: 'fas fa-moon', labelAr: 'إضاءة ليلية / قراءة', labelEn: 'Reading Light' },
];

@Component({
  selector: 'lib-vehicle-service-form-modal',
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
    NzDividerModule,
  ],
  templateUrl: './vehicle-service-form-modal.component.html',
})
export class VehicleServiceFormModalComponent {
  private readonly vehicleServiceService = inject(VehicleServiceService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingItem = input<VehicleServiceDto | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<VehicleServiceDto>();

  readonly isSaving = signal<boolean>(false);
  readonly iconOptions = VEHICLE_SERVICE_ICON_OPTIONS;

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    icon: ['fas fa-wifi', [Validators.maxLength(64)]],
    description: ['', [Validators.maxLength(500)]],
    foreignDescription: ['', [Validators.maxLength(500)]],
    isActive: [true],
  });

  readonly isArabic = () => (this.localization.currentLang || 'ar').startsWith('ar');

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
            icon: item.icon ?? '',
            description: item.description ?? '',
            foreignDescription: item.foreignDescription ?? '',
            isActive: item.isActive ?? true,
          });
        } else {
          this.form.reset({
            name: '',
            foreignName: '',
            icon: 'fas fa-wifi',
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
    const payload: CreateUpdateVehicleServiceDto = {
      name: raw.name.trim(),
      foreignName: raw.foreignName?.trim() || undefined,
      icon: raw.icon?.trim() || undefined,
      description: raw.description?.trim() || undefined,
      foreignDescription: raw.foreignDescription?.trim() || undefined,
      isActive: raw.isActive,
    };

    const editingId = this.editingItem()?.id;
    this.isSaving.set(true);
    this.cdr.markForCheck();

    const request$ = editingId
      ? this.vehicleServiceService.update(editingId, payload)
      : this.vehicleServiceService.create(payload);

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
