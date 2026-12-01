import { TestBed } from '@angular/core/testing';
import { OperationsService } from './services/operations.service';
import { RestService } from '@abp/ng.core';
import { vi } from 'vitest';

describe('OperationsService', () => {
  let service: OperationsService;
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
    service = TestBed.inject(OperationsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
