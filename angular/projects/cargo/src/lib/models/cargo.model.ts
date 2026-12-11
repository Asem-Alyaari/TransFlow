import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export enum ParcelCategory {
  Envelope = 0,
  SmallParcel = 1,
  MediumParcel = 2,
  LargeParcel = 3,
  Fragile = 4,
  Valuable = 5,
}

export enum ParcelPaymentTerm {
  Prepaid = 0,
  CollectAtDestination = 1,
}

export enum ParcelStatus {
  ReceivedAtOrigin = 0,
  AssignedToTrip = 1,
  InTransit = 2,
  ArrivedAtDestination = 3,
  Delivered = 4,
  Returned = 5,
  Damaged = 6,
  Lost = 7,
  Cancelled = 8,
}

export enum BaggageStatus {
  CheckedIn = 0,
  Loaded = 1,
  Delivered = 2,
  Lost = 3,
  Cancelled = 4,
}

export enum CargoPaymentMethod {
  Cash = 0,
  Card = 1,
  Wallet = 2,
}

export enum FareClass {
  Standard = 0,
  FirstClass = 1,
  Vip = 2,
}

export enum TripStatus {
  Scheduled = 0,
  Running = 1,
  Completed = 2,
  Cancelled = 3,
}

export enum BookingStatus {
  Pending = 0,
  Confirmed = 1,
  CheckedIn = 2,
  Cancelled = 3,
  NoShow = 4,
  Completed = 5,
  Refunded = 6,
}

export const PARCEL_STATUS_META: Record<ParcelStatus, { labelKey: string; color: string }> = {
  [ParcelStatus.ReceivedAtOrigin]: { labelKey: 'Cargo::Enum:ParcelStatus.0', color: 'default' },
  [ParcelStatus.AssignedToTrip]: { labelKey: 'Cargo::Enum:ParcelStatus.1', color: 'geekblue' },
  [ParcelStatus.InTransit]: { labelKey: 'Cargo::Enum:ParcelStatus.2', color: 'processing' },
  [ParcelStatus.ArrivedAtDestination]: { labelKey: 'Cargo::Enum:ParcelStatus.3', color: 'gold' },
  [ParcelStatus.Delivered]: { labelKey: 'Cargo::Enum:ParcelStatus.4', color: 'success' },
  [ParcelStatus.Returned]: { labelKey: 'Cargo::Enum:ParcelStatus.5', color: 'purple' },
  [ParcelStatus.Damaged]: { labelKey: 'Cargo::Enum:ParcelStatus.6', color: 'error' },
  [ParcelStatus.Lost]: { labelKey: 'Cargo::Enum:ParcelStatus.7', color: 'magenta' },
  [ParcelStatus.Cancelled]: { labelKey: 'Cargo::Enum:ParcelStatus.8', color: 'red' },
};

export const BAGGAGE_STATUS_META: Record<BaggageStatus, { labelKey: string; color: string }> = {
  [BaggageStatus.CheckedIn]: { labelKey: 'Cargo::Enum:BaggageStatus.0', color: 'blue' },
  [BaggageStatus.Loaded]: { labelKey: 'Cargo::Enum:BaggageStatus.1', color: 'geekblue' },
  [BaggageStatus.Delivered]: { labelKey: 'Cargo::Enum:BaggageStatus.2', color: 'success' },
  [BaggageStatus.Lost]: { labelKey: 'Cargo::Enum:BaggageStatus.3', color: 'error' },
  [BaggageStatus.Cancelled]: { labelKey: 'Cargo::Enum:BaggageStatus.4', color: 'default' },
};

export const PARCEL_CATEGORY_LABELS: Record<ParcelCategory, string> = {
  [ParcelCategory.Envelope]: 'Cargo::Enum:ParcelCategory.0',
  [ParcelCategory.SmallParcel]: 'Cargo::Enum:ParcelCategory.1',
  [ParcelCategory.MediumParcel]: 'Cargo::Enum:ParcelCategory.2',
  [ParcelCategory.LargeParcel]: 'Cargo::Enum:ParcelCategory.3',
  [ParcelCategory.Fragile]: 'Cargo::Enum:ParcelCategory.4',
  [ParcelCategory.Valuable]: 'Cargo::Enum:ParcelCategory.5',
};

export const PAYMENT_TERM_LABELS: Record<ParcelPaymentTerm, string> = {
  [ParcelPaymentTerm.Prepaid]: 'Cargo::Enum:ParcelPaymentTerm.0',
  [ParcelPaymentTerm.CollectAtDestination]: 'Cargo::Enum:ParcelPaymentTerm.1',
};

export const PAYMENT_METHOD_LABELS: Record<CargoPaymentMethod, string> = {
  [CargoPaymentMethod.Cash]: 'Cargo::Enum:CargoPaymentMethod.0',
  [CargoPaymentMethod.Card]: 'Cargo::Enum:CargoPaymentMethod.1',
  [CargoPaymentMethod.Wallet]: 'Cargo::Enum:CargoPaymentMethod.2',
};

export const FARE_CLASS_LABELS: Record<FareClass, string> = {
  [FareClass.Standard]: 'Cargo::Enum:FareClass.0',
  [FareClass.FirstClass]: 'Cargo::Enum:FareClass.1',
  [FareClass.Vip]: 'Cargo::Enum:FareClass.2',
};

export const TRIP_STATUS_LABELS: Record<TripStatus, string> = {
  [TripStatus.Scheduled]: 'Cargo::Enum:TripStatus.0',
  [TripStatus.Running]: 'Cargo::Enum:TripStatus.1',
  [TripStatus.Completed]: 'Cargo::Enum:TripStatus.2',
  [TripStatus.Cancelled]: 'Cargo::Enum:TripStatus.3',
};

export interface StationLookupDto {
  id: string;
  code: string;
  name: string;
  city: string;
}

export interface BaggagePolicyDto {
  id: string;
  fareClass: FareClass;
  freePiecesPerPassenger: number;
  freeWeightKgPerPassenger: number;
  maxWeightPerPieceKg: number;
  extraPieceFee: number;
  extraKgFee: number;
  isActive: boolean;
}

export interface UpdateBaggagePolicyDto {
  freePiecesPerPassenger: number;
  freeWeightKgPerPassenger: number;
  maxWeightPerPieceKg: number;
  extraPieceFee: number;
  extraKgFee: number;
  isActive: boolean;
}

export interface ParcelTariffDto {
  id: string;
  category: ParcelCategory;
  name: string;
  baseWeightKg: number;
  baseFee: number;
  extraKgFee: number;
  volumetricDivisor: number;
  insuranceRatePercent: number;
  minInsuranceFee: number;
  fragileSurcharge: number;
  isActive: boolean;
}

export interface UpdateParcelTariffDto {
  name: string;
  baseWeightKg: number;
  baseFee: number;
  extraKgFee: number;
  volumetricDivisor: number;
  insuranceRatePercent: number;
  minInsuranceFee: number;
  fragileSurcharge: number;
  isActive: boolean;
}

export interface EstimateParcelPriceInputDto {
  category: ParcelCategory;
  actualWeightKg: number;
  lengthCm?: number | null;
  widthCm?: number | null;
  heightCm?: number | null;
  declaredValue: number;
}

export interface ParcelPriceEstimateDto {
  actualWeightKg: number;
  volumetricWeightKg: number;
  chargeableWeightKg: number;
  shippingFee: number;
  fragileFee: number;
  insuranceFee: number;
  totalFee: number;
}

export interface ParcelShipmentListDto {
  id: string;
  waybillNumber: string;
  senderName: string;
  senderPhone: string;
  receiverName: string;
  receiverPhone: string;
  originStationId: string;
  originStationNameSnapshot: string;
  destinationStationId: string;
  destinationStationNameSnapshot: string;
  category: ParcelCategory;
  pieceCount: number;
  actualWeightKg: number;
  chargeableWeightKg: number;
  totalFee: number;
  paymentTerm: ParcelPaymentTerm;
  isPaid: boolean;
  assignedTripId?: string | null;
  assignedTripCodeSnapshot?: string | null;
  assignedTripDateSnapshot?: string | null;
  status: ParcelStatus;
  creationTime: string;
}

export interface ParcelTrackingEventDto {
  id: string;
  status: ParcelStatus;
  stationId?: string | null;
  stationNameSnapshot?: string | null;
  tripId?: string | null;
  tripCodeSnapshot?: string | null;
  notes?: string | null;
  creationTime: string;
}

export interface ParcelShipmentDetailDto extends ParcelShipmentListDto {
  senderIdNumber: string;
  receiverIdNumber?: string | null;
  lengthCm?: number | null;
  widthCm?: number | null;
  heightCm?: number | null;
  volumetricWeightKg: number;
  declaredValue: number;
  contentDescription: string;
  shippingFee: number;
  fragileFee: number;
  insuranceFee: number;
  paymentMethod?: CargoPaymentMethod | null;
  paidAt?: string | null;
  loadedAt?: string | null;
  arrivedAt?: string | null;
  deliveryOtp: string;
  deliveredAt?: string | null;
  receivedByName?: string | null;
  receivedByIdNumber?: string | null;
  deliveryNotes?: string | null;
  trackingEvents: ParcelTrackingEventDto[];
}

export interface GetParcelsInputDto extends PagedAndSortedResultRequestDto {
  filter?: string;
  status?: ParcelStatus;
  originStationId?: string;
  destinationStationId?: string;
  paymentTerm?: ParcelPaymentTerm;
  assignedTripId?: string;
}

export interface CreateParcelShipmentDto {
  senderName: string;
  senderPhone: string;
  senderIdNumber: string;
  receiverName: string;
  receiverPhone: string;
  receiverIdNumber?: string;
  originStationId: string;
  destinationStationId: string;
  category: ParcelCategory;
  pieceCount: number;
  actualWeightKg: number;
  lengthCm?: number | null;
  widthCm?: number | null;
  heightCm?: number | null;
  declaredValue: number;
  contentDescription: string;
  paymentTerm: ParcelPaymentTerm;
  paymentMethod?: CargoPaymentMethod | null;
}

export interface AvailableTripForCargoDto {
  tripId: string;
  tripCode: string;
  routeId: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  arrivalTime?: string | null;
  fareClass: FareClass;
  status: TripStatus;
  vehiclePlateSnapshot?: string | null;
  driverNameSnapshot?: string | null;
  maxCargoWeightKg: number;
  bookedCargoWeightKg: number;
  remainingCargoWeightKg: number;
}

export interface AssignParcelToTripDto {
  tripId: string;
  notes?: string;
}

export interface MarkParcelArrivedDto {
  notes?: string;
}

export interface DeliverParcelDto {
  receivedByName: string;
  receivedByIdNumber: string;
  deliveryOtp?: string;
  paymentMethod?: CargoPaymentMethod | null;
  deliveryNotes?: string;
}

export interface ReportParcelExceptionDto {
  targetStatus: ParcelStatus;
  notes: string;
}

export interface CancelParcelDto {
  reason?: string;
}

export interface BookingSummaryForBaggageDto {
  bookingId: string;
  pnr: string;
  status: BookingStatus;
  primaryPassengerName: string;
  bookerPhone: string;
  outboundTripId: string;
  outboundTripCode: string;
  outboundRouteName: string;
  outboundTripDate: string;
  outboundDepartureTime: string;
  outboundFromStationName: string;
  outboundToStationName: string;
  fareClass: FareClass;
  outboundPassengerCount: number;
}

export interface PassengerBaggageDto {
  id: string;
  bagTagNumber: string;
  bookingId: string;
  pnrSnapshot: string;
  tripId: string;
  tripCodeSnapshot: string;
  routeNameSnapshot: string;
  passengerNameSnapshot: string;
  fareClassSnapshot: FareClass;
  ticketPassengerCount: number;
  pieceCount: number;
  totalWeightKg: number;
  freePiecesAllowed: number;
  freeWeightAllowedKg: number;
  excessPiecesCount: number;
  excessWeightKg: number;
  excessFee: number;
  isPaid: boolean;
  paymentMethod?: CargoPaymentMethod | null;
  paidAt?: string | null;
  status: BaggageStatus;
  notes?: string | null;
  creationTime: string;
}

export interface BaggagePnrLookupResultDto {
  booking: BookingSummaryForBaggageDto;
  policy: BaggagePolicyDto;
  freePiecesAllowed: number;
  freeWeightAllowedKg: number;
  existingBaggages: PassengerBaggageDto[];
}

export interface CalculateBaggageExcessInputDto {
  fareClass: FareClass;
  passengerCount: number;
  pieceCount: number;
  totalWeightKg: number;
}

export interface BaggageExcessCalculationDto {
  freePiecesAllowed: number;
  freeWeightAllowedKg: number;
  excessPiecesCount: number;
  excessWeightKg: number;
  excessFee: number;
}

export interface CheckInBaggageDto {
  pnr: string;
  pieceCount: number;
  totalWeightKg: number;
  paymentMethod?: CargoPaymentMethod | null;
  notes?: string;
}

export interface GetBaggageListInputDto extends PagedAndSortedResultRequestDto {
  filter?: string;
  tripId?: string;
  status?: BaggageStatus;
}

export interface UpdateBaggageStatusDto {
  status: BaggageStatus;
  notes?: string;
}

export interface OperationsTripLookupDto {
  id: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  status: TripStatus;
  maxCargoWeightKg: number;
  bookedCargoWeightKg: number;
}

export interface TripCargoManifestDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  status: TripStatus;
  vehiclePlateSnapshot?: string | null;
  driverNameSnapshot?: string | null;
  maxCargoWeightKg: number;
  bookedCargoWeightKg: number;
  remainingCargoWeightKg: number;
  utilizationPercent: number;
  totalPrepaidAmount: number;
  totalCollectAtDestinationAmount: number;
  totalBaggageFees: number;
  totalPiecesCount: number;
  parcels: ParcelShipmentListDto[];
  baggages: PassengerBaggageDto[];
}
