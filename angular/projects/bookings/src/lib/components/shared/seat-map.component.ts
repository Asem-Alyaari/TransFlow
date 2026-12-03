import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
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
  readonly occupiedSeats = input<string[]>([]);
  readonly selectedSeats = input<string[]>([]);
  readonly disabled = input<boolean>(false);
  readonly maxSelectable = input<number | null>(null);

  readonly selectedSeatsChange = output<string[]>();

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

  toggleSeat(cell: SeatCell): void {
    if (this.disabled() || cell.occupied) {
      return;
    }

    const current = [...this.selectedSeats()];
    const existingIdx = current.findIndex(s => s.toUpperCase() === cell.label.toUpperCase());

    if (existingIdx >= 0) {
      current.splice(existingIdx, 1);
      this.selectedSeatsChange.emit(current);
      return;
    }

    const limit = this.maxSelectable();
    if (limit !== null && limit > 0) {
      if (limit === 1) {
        this.selectedSeatsChange.emit([cell.label]);
        return;
      }
      if (current.length >= limit) {
        // Replace oldest selected seat to match exact passenger count smoothly
        current.shift();
      }
    }

    current.push(cell.label);
    this.selectedSeatsChange.emit(current);
  }
}
