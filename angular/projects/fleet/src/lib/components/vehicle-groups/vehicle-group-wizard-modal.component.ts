import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  computed,
  effect,
  inject,
  input,
  output,
  signal,
  untracked,
} from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { LocalizationPipe, LocalizationService } from '@abp/ng.core';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzCheckboxModule } from 'ng-zorro-antd/checkbox';
import { NzFormModule } from 'ng-zorro-antd/form';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzStepsModule } from 'ng-zorro-antd/steps';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';
import {
  CreateUpdateVehicleGroupDto,
  CreateUpdateVehicleGroupServiceDto,
  SeatCellDefinition,
  SeatCellType,
  SeatDeckDefinition,
  SeatLayoutDocument,
  VehicleGroupDto,
} from '../../models/vehicle-group.model';
import { VehicleServiceDto, VehicleServiceLookupDto } from '../../models/vehicle-service.model';
import { VehicleTypeDto, VehicleTypeLookupDto } from '../../models/vehicle-type.model';
import { VehicleGroupService } from '../../services/vehicle-group.service';
import { VehicleServiceService } from '../../services/vehicle-service.service';
import { VehicleTypeService } from '../../services/vehicle-type.service';
import { VehicleServiceFormModalComponent } from '../vehicle-services/vehicle-service-form-modal.component';
import { VehicleTypeFormModalComponent } from '../vehicle-types/vehicle-type-form-modal.component';

export type DesignerBrushMode = 'toggle' | SeatCellType;

export interface ServiceSelectionRow {
  vehicleServiceId: string;
  name: string;
  foreignName?: string;
  icon?: string;
  description?: string;
  selected: boolean;
  amountOrPercent: number | null;
  isPercentage: boolean;
  currency: string;
  notes: string;
}

@Component({
  selector: 'lib-vehicle-group-wizard-modal',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    ReactiveFormsModule,
    LocalizationPipe,
    NzModalModule,
    NzStepsModule,
    NzFormModule,
    NzInputModule,
    NzInputNumberModule,
    NzSelectModule,
    NzButtonModule,
    NzCheckboxModule,
    NzSwitchModule,
    NzIconModule,
    NzTableModule,
    NzTabsModule,
    NzTagModule,
    NzAlertModule,
    NzSpinModule,
    NzTooltipModule,
    VehicleTypeFormModalComponent,
    VehicleServiceFormModalComponent,
  ],
  templateUrl: './vehicle-group-wizard-modal.component.html',
})
export class VehicleGroupWizardModalComponent {
  private readonly vehicleGroupService = inject(VehicleGroupService);
  private readonly vehicleTypeService = inject(VehicleTypeService);
  private readonly vehicleServiceService = inject(VehicleServiceService);
  private readonly fb = inject(FormBuilder);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly visible = input<boolean>(false);
  readonly editingGroupId = input<string | null>(null);

  readonly visibleChange = output<boolean>();
  readonly saved = output<VehicleGroupDto>();

  // Wizard State (STRICTLY 3 STEPS: 0 = Info, 1 = Design, 2 = Services)
  readonly currentStep = signal<number>(0);
  readonly loadingData = signal<boolean>(false);
  readonly isSaving = signal<boolean>(false);

  // Lookups & inline create modals
  readonly vehicleTypes = signal<VehicleTypeLookupDto[]>([]);
  readonly isTypeModalOpen = signal<boolean>(false);
  readonly isServiceModalOpen = signal<boolean>(false);

  // Step 1 Form
  readonly infoForm = this.fb.nonNullable.group({
    vehicleTypeId: ['', [Validators.required]],
    name: ['', [Validators.required, Validators.maxLength(128)]],
    foreignName: ['', [Validators.maxLength(128)]],
    isActive: [true],
  });

  // Step 2 Seat Designer State
  readonly steeringOnLeft = signal<boolean>(true);
  readonly decksCount = signal<number>(1);
  readonly activeDeckIndex = signal<number>(1);
  readonly autoNumberSeats = signal<boolean>(true);
  readonly alphanumericNumbering = signal<boolean>(true);
  readonly multiSelect = signal<boolean>(false);
  readonly brushMode = signal<DesignerBrushMode>('toggle');
  readonly selectedCellKeys = signal<Set<string>>(new Set());

  readonly deckDimensions = signal<Record<number, { rows: number; columns: number }>>({
    1: { rows: 12, columns: 5 },
    2: { rows: 10, columns: 5 },
  });

  readonly cells = signal<SeatCellDefinition[]>([]);

  readonly activeDeckDim = computed(
    () => this.deckDimensions()[this.activeDeckIndex()] ?? { rows: 12, columns: 5 },
  );

  readonly activeDeckGrid = computed(() => {
    const deck = this.activeDeckIndex();
    const dim = this.activeDeckDim();
    const cellMap = new Map<string, SeatCellDefinition>();
    for (const c of this.cells()) {
      if (c.deckIndex === deck) {
        cellMap.set(`${c.row}-${c.col}`, c);
      }
    }

    const rows: SeatCellDefinition[][] = [];
    for (let r = 0; r < dim.rows; r++) {
      const rowCells: SeatCellDefinition[] = [];
      for (let c = 0; c < dim.columns; c++) {
        rowCells.push(
          cellMap.get(`${r}-${c}`) ?? {
            deckIndex: deck,
            row: r,
            col: c,
            cellType: 'Empty',
            seatLabel: null,
          },
        );
      }
      rows.push(rowCells);
    }
    return rows;
  });

  readonly totalSeats = computed(
    () => this.cells().filter(c => c.cellType === 'Seat').length,
  );

  readonly deckNumbers = computed(() =>
    this.decksCount() === 2 ? [1, 2] : [1],
  );

  // Step 3 Services State
  readonly serviceRows = signal<ServiceSelectionRow[]>([]);

  readonly allServicesSelected = computed(() => {
    const rows = this.serviceRows();
    return rows.length > 0 && rows.every(r => r.selected);
  });

  readonly someServicesSelected = computed(() => {
    const rows = this.serviceRows();
    return rows.some(r => r.selected) && !rows.every(r => r.selected);
  });

  constructor() {
    effect(() => {
      const isVisible = this.visible();
      const editId = this.editingGroupId();
      if (!isVisible) {
        return;
      }
      untracked(() => this.initializeWizard(editId));
    });
  }

  private initializeWizard(editId: string | null): void {
    this.currentStep.set(0);
    this.selectedCellKeys.set(new Set());
    this.multiSelect.set(false);
    this.brushMode.set('toggle');
    this.loadingData.set(true);
    this.cdr.markForCheck();

    this.loadVehicleTypesLookup();

    if (editId) {
      this.vehicleGroupService.get(editId).subscribe({
        next: group => {
          this.infoForm.reset({
            vehicleTypeId: group.vehicleTypeId,
            name: group.name,
            foreignName: group.foreignName ?? '',
            isActive: group.isActive,
          });
          this.steeringOnLeft.set(group.steeringOnLeft);
          this.decksCount.set(group.decksCount);
          this.activeDeckIndex.set(1);
          this.autoNumberSeats.set(group.autoNumberSeats);
          this.alphanumericNumbering.set(group.alphanumericNumbering);
          this.loadLayoutFromJson(group.seatLayoutJson, group.decksCount);
          this.loadServicesLookup(group);
          this.loadingData.set(false);
          this.cdr.markForCheck();
        },
        error: () => {
          this.loadingData.set(false);
          this.cdr.markForCheck();
        },
      });
    } else {
      this.infoForm.reset({
        vehicleTypeId: '',
        name: '',
        foreignName: '',
        isActive: true,
      });
      this.steeringOnLeft.set(true);
      this.decksCount.set(1);
      this.activeDeckIndex.set(1);
      this.autoNumberSeats.set(true);
      this.alphanumericNumbering.set(true);
      this.deckDimensions.set({
        1: { rows: 12, columns: 5 },
        2: { rows: 10, columns: 5 },
      });
      this.cells.set(this.generateDeckCells(1, 12, 5));
      this.renumberAllCells();
      this.loadServicesLookup(null);
      this.loadingData.set(false);
      this.cdr.markForCheck();
    }
  }

  private loadVehicleTypesLookup(selectId?: string): void {
    this.vehicleTypeService.getLookup().subscribe({
      next: list => {
        this.vehicleTypes.set(list ?? []);
        if (selectId) {
          this.infoForm.controls.vehicleTypeId.setValue(selectId);
        }
        this.cdr.markForCheck();
      },
    });
  }

  private loadServicesLookup(group: VehicleGroupDto | null, autoSelectId?: string): void {
    this.vehicleServiceService.getLookup().subscribe({
      next: services => {
        const existingMap = new Map(
          (group?.services ?? []).map(s => [s.vehicleServiceId, s]),
        );
        const currentMap = new Map(
          this.serviceRows().map(r => [r.vehicleServiceId, r]),
        );

        const rows: ServiceSelectionRow[] = (services ?? []).map(svc => {
          const prev = currentMap.get(svc.id);
          const saved = existingMap.get(svc.id);

          if (group === null && prev) {
            return {
              ...prev,
              name: svc.name,
              foreignName: svc.foreignName,
              icon: svc.icon,
              description: svc.description,
            };
          }

          if (saved) {
            return {
              vehicleServiceId: svc.id,
              name: svc.name,
              foreignName: svc.foreignName,
              icon: svc.icon,
              description: svc.description,
              selected: true,
              amountOrPercent: saved.amountOrPercent ?? null,
              isPercentage: saved.isPercentage,
              currency: saved.currency ?? '',
              notes: saved.notes ?? '',
            };
          }

          return {
            vehicleServiceId: svc.id,
            name: svc.name,
            foreignName: svc.foreignName,
            icon: svc.icon,
            description: svc.description,
            selected: autoSelectId === svc.id,
            amountOrPercent: null,
            isPercentage: false,
            currency: '',
            notes: '',
          };
        });

        this.serviceRows.set(rows);
        this.cdr.markForCheck();
      },
    });
  }

  // Inline Type Creation
  openInlineTypeModal(): void {
    this.isTypeModalOpen.set(true);
    this.cdr.markForCheck();
  }

  onInlineTypeCreated(created: VehicleTypeDto): void {
    this.loadVehicleTypesLookup(created.id);
  }

  // Inline Service Creation
  openInlineServiceModal(): void {
    this.isServiceModalOpen.set(true);
    this.cdr.markForCheck();
  }

  onInlineServiceCreated(created: VehicleServiceDto): void {
    this.vehicleServiceService.getLookup().subscribe({
      next: services => {
        const currentMap = new Map(
          this.serviceRows().map(r => [r.vehicleServiceId, r]),
        );
        const updatedRows: ServiceSelectionRow[] = (services ?? []).map(svc => {
          const prev = currentMap.get(svc.id);
          if (prev) {
            return prev;
          }
          return {
            vehicleServiceId: svc.id,
            name: svc.name,
            foreignName: svc.foreignName,
            icon: svc.icon,
            description: svc.description,
            selected: svc.id === created.id,
            amountOrPercent: null,
            isPercentage: false,
            currency: '',
            notes: '',
          };
        });
        this.serviceRows.set(updatedRows);
        this.cdr.markForCheck();
      },
    });
  }

  // Step Navigation
  prevStep(): void {
    if (this.currentStep() > 0) {
      this.currentStep.update(s => s - 1);
      this.cdr.markForCheck();
    }
  }

  nextStep(): void {
    if (this.currentStep() === 0) {
      if (this.infoForm.invalid) {
        Object.values(this.infoForm.controls).forEach(c => {
          c.markAsDirty();
          c.updateValueAndValidity({ onlySelf: true });
        });
        return;
      }
      this.currentStep.set(1);
      this.cdr.markForCheck();
      return;
    }

    if (this.currentStep() === 1) {
      if (this.totalSeats() < 1) {
        this.message.warning(
          this.localization.instant('Fleet::AtLeastOneSeatRequired'),
        );
        return;
      }
      this.currentStep.set(2);
      this.cdr.markForCheck();
    }
  }

  // Seat Designer Actions
  onDecksCountChange(count: number): void {
    const normalized = count >= 2 ? 2 : 1;
    this.decksCount.set(normalized);
    if (this.activeDeckIndex() > normalized) {
      this.activeDeckIndex.set(normalized);
    }
    if (normalized === 2 && !this.cells().some(c => c.deckIndex === 2)) {
      const dim2 = this.deckDimensions()[2] ?? { rows: 10, columns: 5 };
      this.cells.update(prev => [...prev, ...this.generateDeckCells(2, dim2.rows, dim2.columns)]);
    } else if (normalized === 1) {
      this.cells.update(prev => prev.filter(c => c.deckIndex === 1));
    }
    this.selectedCellKeys.set(new Set());
    this.renumberAllCells();
  }

  onDeckDimensionChange(field: 'rows' | 'columns', value: number): void {
    const deck = this.activeDeckIndex();
    const clamped =
      field === 'rows'
        ? Math.max(1, Math.min(30, Math.round(value || 1)))
        : Math.max(2, Math.min(7, Math.round(value || 2)));

    this.deckDimensions.update(dims => ({
      ...dims,
      [deck]: {
        ...(dims[deck] ?? { rows: 12, columns: 5 }),
        [field]: clamped,
      },
    }));
  }

  drawActiveDeck(): void {
    const deck = this.activeDeckIndex();
    const dim = this.activeDeckDim();
    const newDeckCells = this.generateDeckCells(deck, dim.rows, dim.columns);
    this.cells.update(prev => [
      ...prev.filter(c => c.deckIndex !== deck),
      ...newDeckCells,
    ]);
    this.selectedCellKeys.set(new Set());
    this.renumberAllCells();
  }

  clearDesign(): void {
    const deck = this.activeDeckIndex();
    this.cells.update(prev =>
      prev.map(c =>
        c.deckIndex === deck
          ? { ...c, cellType: 'Empty', seatLabel: null }
          : c,
      ),
    );
    this.selectedCellKeys.set(new Set());
    this.renumberAllCells();
  }

  onAutoNumberChange(enabled: boolean): void {
    this.autoNumberSeats.set(enabled);
    if (enabled) {
      this.renumberAllCells();
    }
  }

  onAlphanumericChange(enabled: boolean): void {
    this.alphanumericNumbering.set(enabled);
    this.renumberAllCells();
  }

  onMultiSelectChange(enabled: boolean): void {
    this.multiSelect.set(enabled);
    if (!enabled) {
      this.selectedCellKeys.set(new Set());
    }
  }

  cellKey(cell: SeatCellDefinition): string {
    return `${cell.deckIndex}-${cell.row}-${cell.col}`;
  }

  isCellSelected(cell: SeatCellDefinition): boolean {
    return this.selectedCellKeys().has(this.cellKey(cell));
  }

  onCellClick(cell: SeatCellDefinition): void {
    if (this.multiSelect()) {
      const key = this.cellKey(cell);
      this.selectedCellKeys.update(prev => {
        const next = new Set(prev);
        if (next.has(key)) {
          next.delete(key);
        } else {
          next.add(key);
        }
        return next;
      });
      this.cdr.markForCheck();
      return;
    }

    const mode = this.brushMode();
    const nextType: SeatCellType =
      mode === 'toggle'
        ? cell.cellType === 'Seat'
          ? 'Aisle'
          : 'Seat'
        : mode;

    this.cells.update(prev =>
      prev.map(c =>
        c.deckIndex === cell.deckIndex && c.row === cell.row && c.col === cell.col
          ? { ...c, cellType: nextType }
          : c,
      ),
    );
    this.renumberAllCells();
  }

  applyTypeToSelectedCells(targetType: SeatCellType): void {
    const selected = this.selectedCellKeys();
    if (selected.size === 0) {
      return;
    }

    this.cells.update(prev =>
      prev.map(c =>
        selected.has(this.cellKey(c))
          ? { ...c, cellType: targetType }
          : c,
      ),
    );
    this.selectedCellKeys.set(new Set());
    this.renumberAllCells();
  }

  clearSelection(): void {
    this.selectedCellKeys.set(new Set());
    this.cdr.markForCheck();
  }

  private generateDeckCells(
    deckIndex: number,
    rows: number,
    columns: number,
  ): SeatCellDefinition[] {
    const aisleCol = columns >= 4 ? Math.floor(columns / 2) : -1;
    const generated: SeatCellDefinition[] = [];

    for (let r = 0; r < rows; r++) {
      const isLastRow = r === rows - 1;
      for (let c = 0; c < columns; c++) {
        const isAisle = !isLastRow && aisleCol >= 0 && c === aisleCol;
        generated.push({
          deckIndex,
          row: r,
          col: c,
          cellType: isAisle ? 'Aisle' : 'Seat',
          seatLabel: null,
        });
      }
    }

    return generated;
  }

  private renumberAllCells(): void {
    const autoNum = this.autoNumberSeats();
    const alpha = this.alphanumericNumbering();
    const totalDecks = this.decksCount();
    const letters = ['A', 'B', 'C', 'D', 'E', 'F', 'G'];

    const current = [...this.cells()].sort(
      (a, b) => a.deckIndex - b.deckIndex || a.row - b.row || a.col - b.col,
    );

    if (!autoNum) {
      let fallbackSeq = 1;
      const updated = current.map(c => {
        if (c.cellType !== 'Seat') {
          return { ...c, seatLabel: null };
        }
        return {
          ...c,
          seatLabel: c.seatLabel || String(fallbackSeq++),
        };
      });
      this.cells.set(updated);
      this.cdr.markForCheck();
      return;
    }

    let seqByDeck: Record<number, number> = { 1: 1, 2: 1 };
    const rowSeatLetterIndex = new Map<string, number>();

    const renumbered = current.map(c => {
      if (c.cellType !== 'Seat') {
        return { ...c, seatLabel: null };
      }

      const prefix = totalDecks > 1 ? `D${c.deckIndex}-` : '';
      if (alpha) {
        const rowKey = `${c.deckIndex}-${c.row}`;
        const idx = rowSeatLetterIndex.get(rowKey) ?? 0;
        rowSeatLetterIndex.set(rowKey, idx + 1);
        const letter = letters[idx] ?? `S${idx + 1}`;
        return {
          ...c,
          seatLabel: `${prefix}${c.row + 1}${letter}`,
        };
      } else {
        const seq = seqByDeck[c.deckIndex] ?? 1;
        seqByDeck[c.deckIndex] = seq + 1;
        return {
          ...c,
          seatLabel: `${prefix}${seq}`,
        };
      }
    });

    this.cells.set(renumbered);
    this.cdr.markForCheck();
  }

  private loadLayoutFromJson(json: string, decksCount: number): void {
    try {
      const parsed = JSON.parse(json) as SeatLayoutDocument;
      const dims: Record<number, { rows: number; columns: number }> = {
        1: { rows: 12, columns: 5 },
        2: { rows: 10, columns: 5 },
      };

      for (const d of parsed.decks ?? []) {
        dims[d.deckIndex] = {
          rows: Math.max(1, d.rows || 12),
          columns: Math.max(2, d.columns || 5),
        };
      }

      this.deckDimensions.set(dims);
      const parsedCells: SeatCellDefinition[] = (parsed.cells ?? []).map(c => ({
        deckIndex: c.deckIndex ?? 1,
        row: c.row,
        col: c.col,
        cellType: c.cellType ?? 'Empty',
        seatLabel: c.seatLabel ?? null,
      }));

      if (parsedCells.length > 0) {
        this.cells.set(parsedCells);
      } else {
        this.cells.set(this.generateDeckCells(1, dims[1].rows, dims[1].columns));
        if (decksCount === 2) {
          this.cells.update(prev => [
            ...prev,
            ...this.generateDeckCells(2, dims[2].rows, dims[2].columns),
          ]);
        }
        this.renumberAllCells();
      }
    } catch {
      this.cells.set(this.generateDeckCells(1, 12, 5));
      this.renumberAllCells();
    }
  }

  // Step 3 Services Helpers
  toggleSelectAllServices(checked: boolean): void {
    this.serviceRows.update(rows =>
      rows.map(r => ({
        ...r,
        selected: checked,
      })),
    );
    this.cdr.markForCheck();
  }

  toggleServiceRow(vehicleServiceId: string, checked: boolean): void {
    this.serviceRows.update(rows =>
      rows.map(r =>
        r.vehicleServiceId === vehicleServiceId ? { ...r, selected: checked } : r,
      ),
    );
    this.cdr.markForCheck();
  }

  // Save Group
  close(): void {
    this.visibleChange.emit(false);
  }

  save(): void {
    if (this.infoForm.invalid) {
      this.currentStep.set(0);
      Object.values(this.infoForm.controls).forEach(c => {
        c.markAsDirty();
        c.updateValueAndValidity({ onlySelf: true });
      });
      return;
    }

    if (this.totalSeats() < 1) {
      this.currentStep.set(1);
      this.message.warning(
        this.localization.instant('Fleet::AtLeastOneSeatRequired'),
      );
      return;
    }

    const decks: SeatDeckDefinition[] = this.deckNumbers().map(d => {
      const dim = this.deckDimensions()[d] ?? { rows: 12, columns: 5 };
      return { deckIndex: d, rows: dim.rows, columns: dim.columns };
    });

    const layoutDoc: SeatLayoutDocument = {
      version: 1,
      steeringOnLeft: this.steeringOnLeft(),
      decksCount: this.decksCount(),
      autoNumberSeats: this.autoNumberSeats(),
      alphanumericNumbering: this.alphanumericNumbering(),
      decks,
      cells: this.cells(),
    };

    const services: CreateUpdateVehicleGroupServiceDto[] = this.serviceRows()
      .filter(r => r.selected)
      .map(r => ({
        vehicleServiceId: r.vehicleServiceId,
        amountOrPercent:
          r.amountOrPercent !== null && r.amountOrPercent !== undefined
            ? r.amountOrPercent
            : null,
        isPercentage: r.isPercentage,
        currency: r.currency?.trim() || null,
        notes: r.notes?.trim() || null,
      }));

    const rawInfo = this.infoForm.getRawValue();
    const payload: CreateUpdateVehicleGroupDto = {
      vehicleTypeId: rawInfo.vehicleTypeId,
      name: rawInfo.name.trim(),
      foreignName: rawInfo.foreignName?.trim() || undefined,
      isActive: rawInfo.isActive,
      steeringOnLeft: this.steeringOnLeft(),
      decksCount: this.decksCount(),
      autoNumberSeats: this.autoNumberSeats(),
      alphanumericNumbering: this.alphanumericNumbering(),
      seatLayoutJson: JSON.stringify(layoutDoc),
      services,
    };

    const editId = this.editingGroupId();
    this.isSaving.set(true);
    this.cdr.markForCheck();

    const request$ = editId
      ? this.vehicleGroupService.update(editId, payload)
      : this.vehicleGroupService.create(payload);

    request$.subscribe({
      next: result => {
        this.isSaving.set(false);
        this.visibleChange.emit(false);
        this.message.success(
          this.localization.instant(
            editId ? 'Fleet::UpdatedSuccessfully' : 'Fleet::CreatedSuccessfully',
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
