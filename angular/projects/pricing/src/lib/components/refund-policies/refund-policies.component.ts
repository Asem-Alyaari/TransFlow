import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDrawerModule } from 'ng-zorro-antd/drawer';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSegmentedModule } from 'ng-zorro-antd/segmented';
import { NzSliderModule } from 'ng-zorro-antd/slider';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  ModificationFeeType,
  SaveRefundTierItemDto,
} from '../../models/pricing.model';
import { RefundPolicyService } from '../../services/refund-policy.service';
import { RefundPolicyTimelineComponent } from '../shared/refund-policy-timeline.component';

@Component({
  selector: 'lib-refund-policies',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzButtonModule,
    NzDrawerModule,
    NzInputNumberModule,
    NzSwitchModule,
    NzSegmentedModule,
    NzSliderModule,
    NzTagModule,
    NzSpinModule,
    NzIconModule,
    RefundPolicyTimelineComponent,
  ],
  templateUrl: './refund-policies.component.html',
})
export class RefundPoliciesComponent implements OnInit {
  private readonly refundPolicyService = inject(RefundPolicyService);
  private readonly message = inject(NzMessageService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly localization = inject(LocalizationService);
  private readonly currentLang = toSignal(this.localization.languageChange$, {
    initialValue: this.localization.currentLang,
  });

  get drawerPlacement(): 'left' | 'right' {
    return this.currentLang()?.startsWith('ar') ? 'left' : 'right';
  }

  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly isDrawerOpen = signal(false);

  readonly policyName = signal(this.localization.instant('Pricing::Refund:DefaultPolicyName'));
  readonly freeWindowMinutes = signal(20);
  readonly allowDateChange = signal(true);
  readonly allowSeatChange = signal(true);
  readonly modFeeType = signal<ModificationFeeType>(ModificationFeeType.Fixed);
  readonly modFeeValue = signal(25);
  readonly maxMods = signal(2);
  readonly cutoffHours = signal(6);
  readonly noShowPercent = signal(0);
  readonly tiers = signal<SaveRefundTierItemDto[]>([
    { hoursBeforeDeparture: 48, refundPercent: 100 },
    { hoursBeforeDeparture: 24, refundPercent: 75 },
    { hoursBeforeDeparture: 12, refundPercent: 50 },
    { hoursBeforeDeparture: 0, refundPercent: 0 },
  ]);

  // Interactive Calculator
  readonly demoPrice = signal(200);
  readonly demoHours = signal(36);

  readonly modificationFeeType = ModificationFeeType;
  readonly modFeeOptions = computed(() => {
    this.currentLang();
    return [
      {
        label: this.localization.instant('Pricing::Enum:ModificationFeeType.0'),
        value: ModificationFeeType.Fixed,
      },
      {
        label: this.localization.instant('Pricing::Enum:ModificationFeeType.1'),
        value: ModificationFeeType.Percent,
      },
    ];
  });

  readonly calcResult = computed(() => {
    const price = Math.max(0, Number(this.demoPrice() || 0));
    const hours = Number(this.demoHours() ?? 0);
    const sorted = [...this.tiers()].sort((a, b) => b.hoursBeforeDeparture - a.hoursBeforeDeparture);
    const matched = sorted.find(t => hours >= t.hoursBeforeDeparture);
    const refundPercent = matched ? matched.refundPercent : 0;
    const refundAmount = Number(((price * refundPercent) / 100).toFixed(2));
    const cancellationFee = Number((price - refundAmount).toFixed(2));
    return {
      refundPercent,
      refundAmount,
      cancellationFee,
    };
  });

  ngOnInit(): void {
    this.loadPolicy();
  }

  loadPolicy(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.refundPolicyService.getActivePolicy().subscribe({
      next: policy => {
        this.policyName.set(
          policy.name || this.localization.instant('Pricing::Refund:DefaultPolicyName'),
        );
        this.freeWindowMinutes.set(policy.freeWindowMinutes);
        this.allowDateChange.set(policy.allowDateChange);
        this.allowSeatChange.set(policy.allowSeatChange);
        this.modFeeType.set(policy.modFeeType);
        this.modFeeValue.set(policy.modFeeValue);
        this.maxMods.set(policy.maxMods);
        this.cutoffHours.set(policy.cutoffHours);
        this.noShowPercent.set(policy.noShowPercent);
        this.tiers.set(
          (policy.tiers ?? []).map(t => ({
            id: t.id,
            hoursBeforeDeparture: t.hoursBeforeDeparture,
            refundPercent: t.refundPercent,
          })),
        );
        this.loading.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  addTier(): void {
    const existing = this.tiers();
    let candidateHours = 72;
    while (existing.some(t => t.hoursBeforeDeparture === candidateHours) && candidateHours < 200) {
      candidateHours += 12;
    }
    if (existing.some(t => t.hoursBeforeDeparture === candidateHours)) {
      candidateHours = 1;
      while (existing.some(t => t.hoursBeforeDeparture === candidateHours) && candidateHours < 200) {
        candidateHours++;
      }
    }

    this.tiers.update(list => [
      ...list,
      { hoursBeforeDeparture: Math.min(200, candidateHours), refundPercent: 80 },
    ]);
  }

  removeTier(index: number): void {
    if (this.tiers().length <= 1) {
      return;
    }
    this.tiers.update(list => list.filter((_, i) => i !== index));
  }

  updateTierHours(index: number, value: number | null): void {
    const safe = Math.min(200, Math.max(0, Math.round(Number(value ?? 0))));
    this.tiers.update(list =>
      list.map((item, i) => (i === index ? { ...item, hoursBeforeDeparture: safe } : item)),
    );
  }

  updateTierPercent(index: number, value: number | null): void {
    const safe = Math.min(100, Math.max(0, Math.round(Number(value ?? 0))));
    this.tiers.update(list =>
      list.map((item, i) => (i === index ? { ...item, refundPercent: safe } : item)),
    );
  }

  onModFeeTypeChange(val: string | number): void {
    const nextType = Number(val) as ModificationFeeType;
    this.modFeeType.set(nextType);
    if (nextType === ModificationFeeType.Percent && this.modFeeValue() > 100) {
      this.modFeeValue.set(100);
    }
  }

  saveAndActivate(): void {
    const currentTiers = this.tiers();
    if (currentTiers.length === 0) {
      this.message.warning(this.localization.instant('Pricing::Refund:WarnAtLeastOneTier'));
      return;
    }

    const hoursSet = new Set(currentTiers.map(t => t.hoursBeforeDeparture));
    if (hoursSet.size !== currentTiers.length) {
      this.message.warning(this.localization.instant('Pricing::Refund:WarnDuplicateHours'));
      return;
    }

    this.saving.set(true);
    this.cdr.markForCheck();

    this.refundPolicyService
      .saveAndActivate({
        name: this.policyName(),
        freeWindowMinutes: this.freeWindowMinutes(),
        allowDateChange: this.allowDateChange(),
        allowSeatChange: this.allowSeatChange(),
        modFeeType: this.modFeeType(),
        modFeeValue: this.modFeeValue(),
        maxMods: this.maxMods(),
        cutoffHours: this.cutoffHours(),
        noShowPercent: this.noShowPercent(),
        tiers: currentTiers,
      })
      .subscribe({
        next: updated => {
          this.tiers.set(
            (updated.tiers ?? []).map(t => ({
              id: t.id,
              hoursBeforeDeparture: t.hoursBeforeDeparture,
              refundPercent: t.refundPercent,
            })),
          );
          this.saving.set(false);
          this.message.success(this.localization.instant('Pricing::Refund:SuccessSaved'));
          this.cdr.markForCheck();
        },
        error: () => {
          this.saving.set(false);
          this.cdr.markForCheck();
        },
      });
  }
}
