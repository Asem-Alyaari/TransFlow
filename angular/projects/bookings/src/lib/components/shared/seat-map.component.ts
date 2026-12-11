import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { LocalizationPipe } from '@abp/ng.core';
import { NzIconModule } from 'ng-zorro-antd/icon';

export interface SeatCell {
  label: string;
  occupied: boolean;
  selected: boolean;
}

export interface SeatRow {
  rowNumber: number;
  rightSeats: SeatCell[];
  leftSeats: SeatCell[];
}

export type SeatLayoutCellType = 'Seat' | 'Aisle' | 'Empty' | 'Door' | 'Driver';

export interface ParsedSeatGridCell {
  row: number;
  col: number;
  cellType: SeatLayoutCellType;
  label: string;
  occupied: boolean;
  selected: boolean;
}

export interface ParsedSeatDeck {
  deckIndex: number;
  rows: number;
  columns: number;
  gridRows: ParsedSeatGridCell[][];
}

export interface ParsedSeatLayout {
  steeringOnLeft: boolean;
  decksCount: number;
  decks: ParsedSeatDeck[];
  totalSeats: number;
}

interface RawSeatLayoutDoc {
  steeringOnLeft?: boolean;
  decksCount?: number;
  decks?: { deckIndex: number; rows: number; columns: number }[];
  cells?: {
    deckIndex?: number;
    row: number;
    col: number;
    cellType?: SeatLayoutCellType;
    seatLabel?: string | null;
  }[];
}

@Component({
  selector: 'lib-seat-map',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [LocalizationPipe, NzIconModule],
  templateUrl: './seat-map.component.html',
})
export class SeatMapComponent {
  readonly totalSeats = input<number>(45);
  readonly seatLayout = input<string>('Standard 2+2');
  readonly seatLayoutJson = input<string | null | undefined>(null);
  readonly occupiedSeats = input<string[]>([]);
  readonly selectedSeats = input<string[]>([]);
  readonly disabled = input<boolean>(false);
  readonly maxSelectable = input<number | null>(null);

  readonly selectedSeatsChange = output<string[]>();

  readonly activeDeckIndex = signal<number>(1);

  readonly parsedCustomLayout = computed<ParsedSeatLayout | null>(() => {
    const raw = this.seatLayoutJson();
    if (!raw || !raw.trim()) {
      return null;
    }

    try {
      const doc = JSON.parse(raw) as RawSeatLayoutDoc;
      if (!doc || !Array.isArray(doc.cells) || doc.cells.length === 0) {
        return null;
      }

      const occupiedSet = new Set(this.occupiedSeats().map(s => s.toUpperCase()));
      const selectedSet = new Set(this.selectedSeats().map(s => s.toUpperCase()));
      const decksCount = doc.decksCount && doc.decksCount >= 2 ? 2 : 1;

      const decks: ParsedSeatDeck[] = [];
      let totalSeatCount = 0;

      for (let d = 1; d <= decksCount; d++) {
        const deckCells = doc.cells.filter(c => (c.deckIndex ?? 1) === d);
        const deckDef = doc.decks?.find(x => x.deckIndex === d);
        const maxRow = deckCells.reduce((acc, c) => Math.max(acc, c.row + 1), 0);
        const maxCol = deckCells.reduce((acc, c) => Math.max(acc, c.col + 1), 0);
        const rows = Math.max(1, deckDef?.rows ?? maxRow);
        const columns = Math.max(1, deckDef?.columns ?? maxCol);

        const cellMap = new Map<string, (typeof deckCells)[number]>();
        for (const c of deckCells) {
          cellMap.set(`${c.row}-${c.col}`, c);
        }

        const gridRows: ParsedSeatGridCell[][] = [];
        for (let r = 0; r < rows; r++) {
          const rowCells: ParsedSeatGridCell[] = [];
          for (let c = 0; c < columns; c++) {
            const rawCell = cellMap.get(`${r}-${c}`);
            const cellType = rawCell?.cellType ?? 'Empty';
            const label =
              cellType === 'Seat'
                ? (rawCell?.seatLabel?.trim() || `${++totalSeatCount}`)
                : '';

            if (cellType === 'Seat' && rawCell?.seatLabel?.trim()) {
              totalSeatCount++;
            }

            rowCells.push({
              row: r,
              col: c,
              cellType,
              label,
              occupied: label ? occupiedSet.has(label.toUpperCase()) : false,
              selected: label ? selectedSet.has(label.toUpperCase()) : false,
            });
          }
          gridRows.push(rowCells);
        }

        decks.push({ deckIndex: d, rows, columns, gridRows });
      }

      if (totalSeatCount === 0) {
        return null;
      }

      return {
        steeringOnLeft: doc.steeringOnLeft ?? true,
        decksCount,
        decks,
        totalSeats: totalSeatCount,
      };
    } catch {
      return null;
    }
  });

  readonly activeCustomDeck = computed<ParsedSeatDeck | null>(() => {
    const layout = this.parsedCustomLayout();
    if (!layout) {
      return null;
    }
    return (
      layout.decks.find(d => d.deckIndex === this.activeDeckIndex()) ??
      layout.decks[0] ??
      null
    );
  });

  readonly displayTotalSeats = computed(
    () => this.parsedCustomLayout()?.totalSeats ?? this.totalSeats(),
  );

  readonly rows = computed<SeatRow[]>(() => {
    const total = Math.max(1, this.totalSeats());
    const occupiedSet = new Set(this.occupiedSeats().map(s => s.toUpperCase()));
    const selectedSet = new Set(this.selectedSeats().map(s => s.toUpperCase()));
    const cols = ['A', 'B', 'C', 'D'];

    const rowCount = Math.ceil(total / 4);
    const result: SeatRow[] = [];

    for (let r = 0; r < rowCount; r++) {
      const rowNumber = r + 1;
      const rightSeats: SeatCell[] = [];
      const leftSeats: SeatCell[] = [];

      for (let c = 0; c < 4; c++) {
        const idx = r * 4 + c;
        if (idx >= total) break;
        const label = `${rowNumber}${cols[c]}`;
        const cell: SeatCell = {
          label,
          occupied: occupiedSet.has(label),
          selected: selectedSet.has(label),
        };
        if (c < 2) {
          rightSeats.push(cell);
        } else {
          leftSeats.push(cell);
        }
      }

      result.push({ rowNumber, rightSeats, leftSeats });
    }

    return result;
  });

  toggleSeatByLabel(label: string, occupied: boolean): void {
    if (this.disabled() || occupied || !label) {
      return;
    }

    const current = [...this.selectedSeats()];
    const existingIdx = current.findIndex(s => s.toUpperCase() === label.toUpperCase());

    if (existingIdx >= 0) {
      current.splice(existingIdx, 1);
      this.selectedSeatsChange.emit(current);
      return;
    }

    const limit = this.maxSelectable();
    if (limit !== null && limit > 0) {
      if (limit === 1) {
        this.selectedSeatsChange.emit([label]);
        return;
      }
      if (current.length >= limit) {
        // Replace oldest selected seat to match exact passenger count smoothly
        current.shift();
      }
    }

    current.push(label);
    this.selectedSeatsChange.emit(current);
  }

  toggleSeat(cell: SeatCell): void {
    this.toggleSeatByLabel(cell.label, cell.occupied);
  }
}
