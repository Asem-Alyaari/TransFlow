import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { ModificationFeeType } from '../../models/pricing.model';

export interface TimelineTierItem {
  hoursBeforeDeparture: number;
  refundPercent: number;
}

@Component({
  selector: 'lib-refund-policy-timeline',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [LocalizationPipe, NzTagModule],
  templateUrl: './refund-policy-timeline.component.html',
})
export class RefundPolicyTimelineComponent {
  readonly freeWindowMinutes = input<number>(20);
  readonly tiers = input<TimelineTierItem[]>([]);
  readonly allowDateChange = input<boolean>(true);
  readonly allowSeatChange = input<boolean>(true);
  readonly modFeeType = input<ModificationFeeType>(ModificationFeeType.Fixed);
  readonly modFeeValue = input<number>(25);
  readonly maxMods = input<number>(2);
  readonly cutoffHours = input<number>(6);
  readonly noShowPercent = input<number>(0);

  readonly modificationFeeType = ModificationFeeType;

  readonly sortedTiers = computed(() =>
    [...this.tiers()].sort((a, b) => b.hoursBeforeDeparture - a.hoursBeforeDeparture),
  );

  getBadgeColor(percent: number): string {
    if (percent >= 75) return 'success';
    if (percent >= 40) return 'warning';
    return 'error';
  }

  getBarColorClass(percent: number): string {
    if (percent >= 75) return 'bg-emerald-500';
    if (percent >= 40) return 'bg-amber-500';
    return 'bg-rose-500';
  }
}
