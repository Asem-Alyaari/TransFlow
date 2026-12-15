import { DecimalPipe } from '@angular/common';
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
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { CurrencyDto } from '../../models/setup.model';
import { CurrencyService } from '../../services/currency.service';
import { CurrencyFormModalComponent } from './currency-form-modal.component';

@Component({
  selector: 'lib-currencies',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe,
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzInputModule,
    NzIconModule,
    NzTooltipModule,
    NzPopconfirmModule,
    CurrencyFormModalComponent,
  ],
  templateUrl: './currencies.component.html',
})
export class CurrenciesComponent implements OnInit {
  private readonly currencyService = inject(CurrencyService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly currencies = signal<CurrencyDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly sorting = signal<string | undefined>(undefined);
  readonly filter = signal('');

  readonly isModalOpen = signal(false);
  readonly editingItem = signal<CurrencyDto | null>(null);

  ngOnInit(): void {
    this.loadCurrencies();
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
    this.loadCurrencies();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadCurrencies();
  }

  loadCurrencies(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.currencyService
      .getList({
        filter: this.filter().trim() || undefined,
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: result => {
          this.currencies.set(result.items ?? []);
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

  openEditModal(item: CurrencyDto): void {
    this.editingItem.set(item);
    this.isModalOpen.set(true);
  }

  onModalSaved(): void {
    this.loadCurrencies();
  }

  loadStandardCatalog(): void {
    this.currencyService.getStandardCatalog().subscribe({
      next: items => {
        this.message.success(
          this.localization.instant('::Setup:CatalogLoaded', items.length.toString()),
        );
      },
    });
  }

  delete(item: CurrencyDto): void {
    this.currencyService.delete(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('::Setup:DeletedSuccessfully'));
        this.loadCurrencies();
      },
    });
  }
}
