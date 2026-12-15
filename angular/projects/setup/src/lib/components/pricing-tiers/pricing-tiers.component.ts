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
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { PricingTierDto } from '../../models/setup.model';
import { PricingTierService } from '../../services/pricing-tier.service';
import { PricingTierFormModalComponent } from './pricing-tier-form-modal.component';

@Component({
  selector: 'lib-pricing-tiers',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzIconModule,
    NzInputModule,
    NzTooltipModule,
    NzPopconfirmModule,
    NzSelectModule,
    PricingTierFormModalComponent,
  ],
  templateUrl: './pricing-tiers.component.html',
})
export class PricingTiersComponent implements OnInit {
  private readonly pricingTierService = inject(PricingTierService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly pricingTiers = signal<PricingTierDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly sorting = signal<string | undefined>(undefined);
  readonly filter = signal('');
  readonly selectedCurrent = signal<boolean | undefined>(undefined);
  readonly selectedActive = signal<boolean | undefined>(undefined);

  readonly isModalOpen = signal(false);
  readonly editingItem = signal<PricingTierDto | null>(null);

  readonly currentOptions: { value: boolean | null; labelKey: string }[] = [
    { value: null, labelKey: '::Setup:FilterAll' },
    { value: true, labelKey: '::Setup:FilterYes' },
    { value: false, labelKey: '::Setup:FilterNo' },
  ];

  readonly activeOptions: { value: boolean | null; labelKey: string }[] = [
    { value: null, labelKey: '::Setup:FilterAll' },
    { value: true, labelKey: '::Setup:FilterActive' },
    { value: false, labelKey: '::Setup:FilterInactive' },
  ];

  ngOnInit(): void {
    this.loadPricingTiers();
  }

  onQueryParamsChange(params: NzTableQueryParams): void {
    this.pageIndex.set(params.pageIndex);
    this.pageSize.set(params.pageSize);
    const activeSort = params.sort.find(s => s.value !== null);
    this.sorting.set(
      activeSort
        ? `${activeSort.key} ${activeSort.value === 'ascend' ? 'asc' : 'desc'}`
        : undefined,
    );
    this.loadPricingTiers();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadPricingTiers();
  }

  onCurrentFilterChange(value: boolean | null | undefined): void {
    this.selectedCurrent.set(value ?? undefined);
    this.pageIndex.set(1);
    this.loadPricingTiers();
  }

  onActiveFilterChange(value: boolean | null | undefined): void {
    this.selectedActive.set(value ?? undefined);
    this.pageIndex.set(1);
    this.loadPricingTiers();
  }

  loadPricingTiers(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.pricingTierService
      .getList({
        filter: this.filter().trim() || undefined,
        isCurrent: this.selectedCurrent(),
        isActive: this.selectedActive(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: result => {
          this.pricingTiers.set(result.items ?? []);
          this.totalCount.set(result.totalCount ?? 0);
          this.loading.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loading.set(false);
          this.cdr.markForCheck();
        },
      });
  }

  openCreateModal(): void {
    this.editingItem.set(null);
    this.isModalOpen.set(true);
  }

  openEditModal(item: PricingTierDto): void {
    this.editingItem.set(item);
    this.isModalOpen.set(true);
  }

  onModalSaved(): void {
    this.loadPricingTiers();
  }

  toggleCurrent(item: PricingTierDto): void {
    this.pricingTierService.toggleCurrent(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:SetCurrentSuccess'));
        this.loadPricingTiers();
      },
    });
  }

  toggleActive(item: PricingTierDto): void {
    this.pricingTierService.toggleActive(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:UpdatedSuccessfully'));
        this.loadPricingTiers();
      },
    });
  }

  delete(item: PricingTierDto): void {
    this.pricingTierService.delete(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:DeletedSuccessfully'));
        this.loadPricingTiers();
      },
    });
  }
}
