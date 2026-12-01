import { TestBed } from '@angular/core/testing';
import { FleetService } from './services/fleet.service';
import { RestService } from '@abp/ng.core';
import { vi } from 'vitest';

describe('FleetService', () => {
  let service: FleetService;
  const mockRestService = {
    request: vi.fn(),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        {
          provide: RestService,
          useValue: mockRestService,
        },
      ],
    });
    service = TestBed.inject(FleetService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
