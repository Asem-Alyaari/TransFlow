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
import { StationDto } from '../../models/operations.model';
import { StationService } from '../../services/station.service';
import { StationFormModalComponent } from './station-form-modal.component';

@Component({
  selector: 'lib-stations',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzTableModule,
    NzButtonModule,
    NzTagModule,
    NzInputModule,
    NzSelectModule,
    NzPopconfirmModule,
    NzIconModule,
    NzTooltipModule,
    StationFormModalComponent,
  ],
  templateUrl: './stations.component.html',
})
export class StationsComponent implements OnInit {
  private readonly stationService = inject(StationService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly stations = signal<StationDto[]>([]);
  readonly totalCount = signal(0);
  readonly loading = signal(false);
  readonly pageIndex = signal(1);
  readonly pageSize = signal(10);
  readonly sorting = signal<string | undefined>(undefined);

  readonly filter = signal('');
  readonly selectedActive = signal<boolean | undefined>(undefined);

  readonly statusOptions: { value: boolean | undefined; labelKey: string }[] = [
    { value: undefined, labelKey: 'Operations::All' },
    { value: true, labelKey: 'Operations::Active' },
    { value: false, labelKey: 'Operations::Inactive' },
  ];

  // Modal state
  readonly isModalOpen = signal(false);
  readonly editingStation = signal<StationDto | null>(null);

  ngOnInit(): void {
    this.loadStations();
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
    this.loadStations();
  }

  onSearchChange(value: string): void {
    this.filter.set(value);
    this.pageIndex.set(1);
    this.loadStations();
  }

  onActiveFilterChange(val: boolean | null | undefined): void {
    this.selectedActive.set(val === null || val === undefined ? undefined : val);
    this.pageIndex.set(1);
    this.loadStations();
  }

  loadStations(): void {
    this.loading.set(true);
    this.cdr.markForCheck();

    this.stationService
      .getList({
        filter: this.filter().trim() || undefined,
        isActive: this.selectedActive(),
        sorting: this.sorting(),
        skipCount: (this.pageIndex() - 1) * this.pageSize(),
        maxResultCount: this.pageSize(),
      })
      .subscribe({
        next: res => {
          this.stations.set(res.items ?? []);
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
    this.editingStation.set(null);
    this.isModalOpen.set(true);
  }

  openEditModal(station: StationDto): void {
    this.editingStation.set(station);
    this.isModalOpen.set(true);
  }

  onModalSaved(): void {
    this.loadStations();
  }

  toggleActive(station: StationDto): void {
    this.stationService.toggleActive(station.id).subscribe({
      next: updated => {
        this.message.success(
          this.localization.instant(
            updated.isActive
              ? 'Operations::Stations:ActivatedSuccess'
              : 'Operations::Stations:DeactivatedSuccess',
          ),
        );
        this.loadStations();
      },
    });
  }

  deleteStation(station: StationDto): void {
    this.stationService.delete(station.id).subscribe({
      next: () => {
        this.message.success(this.localization.instant('Operations::StationDeleted'));
        this.loadStations();
      },
    });
  }
}
