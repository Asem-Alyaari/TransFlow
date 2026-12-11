export enum TripStatus {
  Scheduled = 0,
  Running = 1,
  Completed = 2,
  Cancelled = 3,
}

export interface DashboardKpisDto {
  totalTrips: number;
  occupancyRate: number;
  todayRevenue: number;
  ticketRevenue?: number;
  cargoRevenue?: number;
  alertsCount: number;
}

export interface LowOccupancyTripAlertDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  departureTime: string;
  bookedSeats: number;
  totalSeats: number;
  occupancyPercent: number;
}

export interface DashboardTodayTripDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  bookedSeats: number;
  totalSeats: number;
  occupancyPercent: number;
  status: TripStatus;
}

export interface DashboardNotificationDto {
  id: string;
  category: 'LicenseExpiring' | 'TripIssue' | 'LowOccupancy' | 'OpenRfq' | string;
  severity: 'error' | 'warning' | 'info' | string;
  title: string;
  description: string;
  timestamp?: string;
}

export interface FleetQuickSummaryDto {
  totalVehicles: number;
  activeVehicles: number;
  maintenanceVehicles: number;
  inactiveVehicles: number;
}

export interface DriverQuickSummaryDto {
  totalDrivers: number;
  activeDrivers: number;
  offDutyDrivers: number;
  onLeaveDrivers: number;
  expiringLicensesCount: number;
}

export interface OperatorDashboardDto {
  date: string;
  kpis: DashboardKpisDto;
  lowOccupancyTrips: LowOccupancyTripAlertDto[];
  todayTrips: DashboardTodayTripDto[];
  notifications: DashboardNotificationDto[];
  fleetSummary: FleetQuickSummaryDto;
  driverSummary: DriverQuickSummaryDto;
}
