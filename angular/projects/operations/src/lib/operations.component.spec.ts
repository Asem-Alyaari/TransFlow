import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OperationsComponent } from './components/operations.component';
import { OperationsService } from '@trans-flow/operations';
import { of } from 'rxjs';
import { vi } from 'vitest';

describe('OperationsComponent', () => {
  let component: OperationsComponent;
  let fixture: ComponentFixture<OperationsComponent>;
  const mockOperationsService = {
    sample: vi.fn().mockReturnValue(of([])),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OperationsComponent],
      providers: [
        {
          provide: OperationsService,
          useValue: mockOperationsService,
        },
      ],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OperationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
