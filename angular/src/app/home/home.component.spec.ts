import { CoreTestingModule } from '@abp/ng.core/testing';
import { ThemeSharedTestingModule } from '@abp/ng.theme.shared/testing';
import { ConfigStateService, PermissionService } from '@abp/ng.core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { vi } from 'vitest';
import { OperatorDashboardService } from '../operator-dashboard/services/operator-dashboard.service';
import { HomeComponent } from './home.component';

describe('HomeComponent', () => {
  let fixture: ComponentFixture<HomeComponent>;
  let mockPermissionService: { getGrantedPolicy: ReturnType<typeof vi.fn> };
  let mockDashboardService: { get: ReturnType<typeof vi.fn> };
  let mockConfigState: {
    getOne$: ReturnType<typeof vi.fn>;
    getOne: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    mockPermissionService = {
      getGrantedPolicy: vi.fn().mockReturnValue(true),
    };
    mockDashboardService = {
      get: vi.fn().mockReturnValue(
        of({
          date: '2026-12-03',
          kpis: { totalTrips: 5, occupancyRate: 72, todayRevenue: 12000, alertsCount: 1 },
          lowOccupancyTrips: [],
          todayTrips: [],
          notifications: [],
          fleetSummary: {
            totalVehicles: 10,
            activeVehicles: 8,
            maintenanceVehicles: 1,
            inactiveVehicles: 1,
          },
          driverSummary: {
            totalDrivers: 12,
            activeDrivers: 10,
            offDutyDrivers: 1,
            onLeaveDrivers: 1,
            expiringLicensesCount: 0,
          },
        }),
      ),
    };
    mockConfigState = {
      getOne$: vi.fn().mockReturnValue(of({ isAuthenticated: true, userName: 'operator' })),
      getOne: vi.fn().mockReturnValue({ isAuthenticated: true, userName: 'operator' }),
    };

    await TestBed.configureTestingModule({
      imports: [
        CoreTestingModule.withConfig(),
        ThemeSharedTestingModule.withConfig(),
        HomeComponent,
      ],
      providers: [
        provideRouter([]),
        { provide: PermissionService, useValue: mockPermissionService },
        { provide: OperatorDashboardService, useValue: mockDashboardService },
        { provide: ConfigStateService, useValue: mockConfigState },
      ],
    }).compileComponents();
  });

  it('should create and load dashboard summary when permitted', () => {
    fixture = TestBed.createComponent(HomeComponent);
    fixture.detectChanges();
    expect(fixture.componentInstance).toBeTruthy();
    expect(mockDashboardService.get).toHaveBeenCalledTimes(1);
  });

  it('should not call dashboard service when TransFlow.OperatorDashboard is denied', () => {
    mockPermissionService.getGrantedPolicy.mockReturnValue(false);
    fixture = TestBed.createComponent(HomeComponent);
    fixture.detectChanges();
    expect(mockDashboardService.get).not.toHaveBeenCalled();
  });
});
