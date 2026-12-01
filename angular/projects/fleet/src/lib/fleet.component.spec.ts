import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FleetComponent } from './components/fleet.component';
import { FleetService } from '@trans-flow/fleet';
import { of } from 'rxjs';
import { vi } from 'vitest';

describe('FleetComponent', () => {
  let component: FleetComponent;
  let fixture: ComponentFixture<FleetComponent>;
  const mockFleetService = {
    sample: vi.fn().mockReturnValue(of([])),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FleetComponent],
      providers: [
        {
          provide: FleetService,
          useValue: mockFleetService,
        },
      ],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(FleetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
