import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  LocalizationPipe,
  LocalizationService,
  PermissionDirective,
  PermissionService,
} from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule, NzTableQueryParams } from 'ng-zorro-antd/table';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { VehicleServiceDto } from '../../models/vehicle-service.model';
import { VehicleServiceService } from '../../services/vehicle-service.service';
import { VehicleServiceFormModalComponent } from './vehicle-service-form-modal.component';

@Component({
  selector: 'lib-vehicle-services',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzSwitchModule,
    NzPopconfirmModule,
    NzIconModule,
    NzTooltipModule,
    VehicleServiceFormModalComponent,
  ],
  templateUrl: './vehicle-services.component.html',
})
export class VehicleServicesComponent implements OnInit {
  private readonly vehicleServiceService = inject(VehicleServiceService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly permissionService = inject(PermissionService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly items = signal<VehicleServiceDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly pageIndex = signal<number>(1);
  readonly pageSize = signal<number>(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal<string>('');
  readonly activeFilter = signal<boolean | undefined>(undefined);
  readonly togglingId = signal<string | undefined>(undefined);

  readonly isModalOpen = signal<boolean>(false);
  readonly editingItem = signal<VehicleServiceDto | null>(null);

  readonly canEdit = () =>
    this.permissionService.getGrantedPolicy('Fleet.VehicleServices.Edit');

  ngOnInit(): void {
    this.loadItems();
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
    this.loadItems();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadItems();
  }

  onActiveFilterChange(val: boolean | undefined): void {
    this.activeFilter.set(val);
    this.pageIndex.set(1);
    this.loadItems();
  }

  loadItems(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.vehicleServiceService
      .getList({
        filter: this.filter().trim() || undefined,
        isActive: this.activeFilter(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.items.set(res.items ?? []);
          this.totalCount.set(res.totalCount ?? 0);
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
    this.cdr.markForCheck();
  }

  openEditModal(item: VehicleServiceDto): void {
    this.editingItem.set(item);
    this.isModalOpen.set(true);
    this.cdr.markForCheck();
  }

  onSaved(): void {
    this.loadItems();
  }

  toggleActive(item: VehicleServiceDto): void {
    this.togglingId.set(item.id);
    this.cdr.markForCheck();

    this.vehicleServiceService.toggleActive(item.id).subscribe({
      next: updated => {
        this.items.update(list => list.map(x => (x.id === updated.id ? updated : x)));
        this.togglingId.set(undefined);
        this.message.success(this.localization.instant('Fleet::StatusUpdatedSuccessfully'));
        this.cdr.markForCheck();
      },
      error: () => {
        this.togglingId.set(undefined);
        this.cdr.markForCheck();
      },
    });
  }

  delete(item: VehicleServiceDto): void {
    this.vehicleServiceService.delete(item.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Fleet::DeletedSuccessfully'));
        this.loadItems();
        this.cdr.markForCheck();
      },
      error: () => {
        this.cdr.markForCheck();
      },
    });
  }
}
