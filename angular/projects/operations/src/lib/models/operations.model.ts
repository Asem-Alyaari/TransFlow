import { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export enum TripStatus {
  Scheduled = 0,
  Running = 1,
  Completed = 2,
  Cancelled = 3,
}

export enum FareClass {
  Standard = 0,
  FirstClass = 1,
  Vip = 2,
}

export enum TripIssueType {
  Delay = 0,
  Breakdown = 1,
  Accident = 2,
  PassengerIssue = 3,
  Other = 4,
}

export interface StationLookupDto {
  id: string;
  code: string;
  name: string;
  city: string;
}

export interface StationCountryLookupDto {
  id: string;
  name: string;
  code: string;
}

export interface StationCityLookupDto {
  id: string;
  countryId: string;
  name: string;
  code: string;
}

export interface StationDto {
  id: string;
  code: string;
  name: string;
  city: string;
  countryId?: string;
  cityId?: string;
  foreignName?: string;
  isActive: boolean;
  usedInRoutesCount: number;
  creationTime: string;
  creatorId?: string;
  lastModificationTime?: string;
  lastModifierId?: string;
}

export interface CreateUpdateStationDto {
  code: string;
  name: string;
  foreignName?: string;
  countryId: string;
  cityId: string;
  isActive: boolean;
}

export interface GetStationsInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  city?: string;
  isActive?: boolean;
}

export interface RouteCardDto {
  id: string;
  shortName: string;
  name: string;
  totalDistanceKm: number;
  estimatedDurationMinutes: number;
  isActive: boolean;
  stationCount: number;
  activeTripsCount: number;
}

export interface RouteStopDto {
  id: string;
  stationId: string;
  stationName: string;
  stationCode: string;
  city: string;
  stopOrder: number;
  allowPickup: boolean;
  allowDropoff: boolean;
  distanceFromOriginKm: number;
  arrivalOffsetMinutes: number;
  departureOffsetMinutes: number;
}

export interface RouteDetailDto {
  id: string;
  shortName: string;
  name: string;
  totalDistanceKm: number;
  estimatedDurationMinutes: number;
  isActive: boolean;
  stops: RouteStopDto[];
}

export interface CreateUpdateRouteStopDto {
  stationId: string;
  stopOrder: number;
  allowPickup: boolean;
  allowDropoff: boolean;
  distanceFromOriginKm: number;
  arrivalOffsetMinutes: number;
  departureOffsetMinutes: number;
}

export interface CreateUpdateRouteDto {
  shortName: string;
  name: string;
  totalDistanceKm: number;
  estimatedDurationMinutes: number;
  isActive: boolean;
  stops: CreateUpdateRouteStopDto[];
}

export interface GetRoutesInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  isActive?: boolean;
}

export interface RouteLookupDto {
  id: string;
  shortName: string;
  name: string;
  isActive: boolean;
}

export interface TripDto {
  id: string;
  tripCode: string;
  routeId: string;
  routeName: string;
  routeShortName: string;
  tripDate: string;
  departureTime: string;
  fareClass: FareClass;
  vehicleId?: string;
  vehicleModelSnapshot?: string;
  vehiclePlateSnapshot?: string;
  driverId?: string;
  driverNameSnapshot?: string;
  totalSeats: number;
  bookedSeats: number;
  status: TripStatus;
  actualDepartureTime?: string;
  actualArrivalTime?: string;
}

export interface GetTripsInput extends PagedAndSortedResultRequestDto {
  tripDate?: string;
  routeId?: string;
  status?: TripStatus;
  filter?: string;
}

export interface CreateTripDto {
  routeId: string;
  tripDate: string;
  departureTime: string;
  fareClass: FareClass;
  vehicleId?: string;
  driverId?: string;
}

export interface BulkGenerateTripsDto {
  routeId: string;
  startDate: string;
  endDate: string;
  departureTimes: string;
  fareClass: FareClass;
  vehicleId?: string;
  driverId?: string;
}

export interface FleetVehicleLookupDto {
  id: string;
  plateNumber: string;
  type: string;
  capacity: number;
  seatLayout: string;
  status: number;
}

export interface FleetDriverLookupDto {
  id: string;
  name: string;
  phoneNumber: string;
  licenseNumber: string;
  status: number;
}

export interface DailyDispatchDashboardDto {
  date: string;
  totalTrips: number;
  scheduledCount: number;
  runningCount: number;
  completedCount: number;
  cancelledCount: number;
  trips: DispatchTripDto[];
  timeline: DispatchTimelineItemDto[];
}

export interface DispatchTripDto {
  id: string;
  tripCode: string;
  routeName: string;
  routeShortName: string;
  departureTime: string;
  vehicleModelSnapshot?: string;
  vehiclePlateSnapshot?: string;
  driverNameSnapshot?: string;
  bookedSeats: number;
  totalSeats: number;
  occupancyPercentage: number;
  status: TripStatus;
  actualDepartureTime?: string;
  actualArrivalTime?: string;
  issuesCount: number;
}

export interface DispatchTimelineItemDto {
  time: string;
  tripId: string;
  tripCode: string;
  routeName: string;
  description: string;
  status: TripStatus;
  isIssue: boolean;
}

export interface TripIssueDto {
  id: string;
  tripId: string;
  type: TripIssueType;
  description: string;
  isResolved: boolean;
  resolvedAt?: string;
  creationTime: string;
}

export interface ReportTripIssueDto {
  type: TripIssueType;
  description: string;
}

export interface ManifestTripLookupDto {
  id: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  status: TripStatus;
}

export interface TripManifestDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  vehiclePlate?: string;
  driverName?: string;
  checkedInCount: number;
  notCheckedInCount: number;
  totalCount: number;
  passengers: ManifestPassengerDto[];
}

export interface ManifestPassengerDto {
  id: string;
  tripId: string;
  pnr: string;
  passengerName: string;
  idNumber: string;
  seatNumber: string;
  pickupStationName: string;
  dropoffStationName: string;
  isCheckedIn: boolean;
  checkedInAt?: string;
}
