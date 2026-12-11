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
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import { VehicleGroupListDto } from '../../models/vehicle-group.model';
import { VehicleTypeLookupDto } from '../../models/vehicle-type.model';
import { VehicleGroupService } from '../../services/vehicle-group.service';
import { VehicleTypeService } from '../../services/vehicle-type.service';
import { VehicleGroupWizardModalComponent } from './vehicle-group-wizard-modal.component';

@Component({
  selector: 'lib-vehicle-groups',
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
    NzTagModule,
    NzPopconfirmModule,
    NzIconModule,
    NzTooltipModule,
    VehicleGroupWizardModalComponent,
  ],
  templateUrl: './vehicle-groups.component.html',
})
export class VehicleGroupsComponent implements OnInit {
  private readonly vehicleGroupService = inject(VehicleGroupService);
  private readonly vehicleTypeService = inject(VehicleTypeService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly permissionService = inject(PermissionService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly items = signal<VehicleGroupListDto[]>([]);
  readonly vehicleTypes = signal<VehicleTypeLookupDto[]>([]);
  readonly totalCount = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly pageIndex = signal<number>(1);
  readonly pageSize = signal<number>(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal<string>('');
  readonly selectedTypeId = signal<string | undefined>(undefined);
  readonly activeFilter = signal<boolean | undefined>(undefined);
  readonly togglingId = signal<string | undefined>(undefined);

  readonly isWizardOpen = signal<boolean>(false);
  readonly editingGroupId = signal<string | null>(null);

  readonly canEdit = () =>
    this.permissionService.getGrantedPolicy('Fleet.VehicleGroups.Edit');

  ngOnInit(): void {
    this.loadTypeLookup();
    this.loadItems();
  }

  loadTypeLookup(): void {
    this.vehicleTypeService.getLookup().subscribe({
      next: list => {
        this.vehicleTypes.set(list ?? []);
        this.cdr.markForCheck();
      },
    });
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

  onTypeFilterChange(typeId: string | undefined): void {
    this.selectedTypeId.set(typeId);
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

    this.vehicleGroupService
      .getList({
        filter: this.filter().trim() || undefined,
        vehicleTypeId: this.selectedTypeId(),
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

  openCreateWizard(): void {
    this.editingGroupId.set(null);
    this.isWizardOpen.set(true);
    this.cdr.markForCheck();
  }

  openEditWizard(item: VehicleGroupListDto): void {
    this.editingGroupId.set(item.id);
    this.isWizardOpen.set(true);
    this.cdr.markForCheck();
  }

  onSaved(): void {
    this.loadTypeLookup();
    this.loadItems();
  }

  toggleActive(item: VehicleGroupListDto): void {
    this.togglingId.set(item.id);
    this.cdr.markForCheck();

    this.vehicleGroupService.toggleActive(item.id).subscribe({
      next: updated => {
        this.items.update(list =>
          list.map(x => (x.id === updated.id ? { ...x, isActive: updated.isActive } : x)),
        );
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

  delete(item: VehicleGroupListDto): void {
    this.vehicleGroupService.delete(item.id).subscribe({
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
