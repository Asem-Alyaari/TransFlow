import { PagedAndSortedResultRequestDto } from '@abp/ng.core';
import {
  FareClass,
  FleetVehicleLookupDto,
  StationLookupDto,
} from '@trans-flow/operations';
import { RefundPolicyDto } from '@trans-flow/pricing';

export { FareClass, FleetVehicleLookupDto, RefundPolicyDto, StationLookupDto };

export enum TripBookingType {
  OneWay = 0,
  RoundTrip = 1,
}

export enum BookingLegType {
  Outbound = 0,
  Return = 1,
}

export enum PaymentMethod {
  Cash = 0,
  Card = 1,
  Wallet = 2,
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

export enum RfqStatus {
  Open = 0,
  QuotesReceived = 1,
  Awarded = 2,
  Expired = 3,
}

export enum QuoteStatus {
  Submitted = 0,
  Accepted = 1,
  Rejected = 2,
}

export enum RfqPurpose {
  TourismTrip = 0,
  CorporateEvent = 1,
}

export enum RentalBusType {
  Tourism50 = 0,
  Minibus28 = 1,
  Vip = 2,
}

export const RENTAL_INCLUDED_SERVICES: readonly string[] = [
  'سائق',
  'وقود',
  'مرشد سياحي',
  'تكييف',
  'واي فاي',
  'مياه ومشروبات',
];

export const BOOKING_STATUS_META: Record<
  BookingStatus,
  { label: string; color: string }
> = {
  [BookingStatus.Pending]: { label: 'معلق', color: 'gold' },
  [BookingStatus.Confirmed]: { label: 'مؤكد', color: 'green' },
  [BookingStatus.CheckedIn]: { label: 'تم الصعود', color: 'blue' },
  [BookingStatus.Cancelled]: { label: 'ملغى', color: 'red' },
  [BookingStatus.NoShow]: { label: 'لم يحضر', color: 'default' },
  [BookingStatus.Completed]: { label: 'مكتمل', color: 'green' },
  [BookingStatus.Refunded]: { label: 'مسترجع', color: 'purple' },
};

export const RFQ_STATUS_META: Record<RfqStatus, { label: string; color: string }> = {
  [RfqStatus.Open]: { label: 'جديد', color: 'blue' },
  [RfqStatus.QuotesReceived]: { label: 'تم الرد', color: 'orange' },
  [RfqStatus.Awarded]: { label: 'فاز العرض', color: 'green' },
  [RfqStatus.Expired]: { label: 'منتهي', color: 'default' },
};

export const QUOTE_STATUS_META: Record<
  QuoteStatus,
  { label: string; color: string }
> = {
  [QuoteStatus.Submitted]: { label: 'تم الإرسال', color: 'blue' },
  [QuoteStatus.Accepted]: { label: 'مقبول', color: 'green' },
  [QuoteStatus.Rejected]: { label: 'مرفوض', color: 'red' },
};

export const RFQ_PURPOSE_LABELS: Record<RfqPurpose, string> = {
  [RfqPurpose.TourismTrip]: 'رحلة سياحية',
  [RfqPurpose.CorporateEvent]: 'فعالية مؤسسية',
};

export const RENTAL_BUS_TYPE_LABELS: Record<RentalBusType, string> = {
  [RentalBusType.Tourism50]: 'أتوبيس سياحي 50 راكب',
  [RentalBusType.Minibus28]: 'ميني باص 28 راكب',
  [RentalBusType.Vip]: 'أتوبيس VIP',
};

export const PAYMENT_METHOD_LABELS: Record<PaymentMethod, string> = {
  [PaymentMethod.Cash]: 'نقدي',
  [PaymentMethod.Card]: 'بطاقة',
  [PaymentMethod.Wallet]: 'محفظة',
};

export const FARE_CLASS_LABELS: Record<FareClass, { label: string; color: string }> = {
  [FareClass.Standard]: { label: 'عادي', color: 'blue' },
  [FareClass.FirstClass]: { label: 'أولى / سياحي', color: 'cyan' },
  [FareClass.Vip]: { label: 'VIP', color: 'gold' },
};

// POS DTOs
export interface PosTripSearchInputDto {
  fromStationId: string;
  toStationId: string;
  date: string;
  requiredSeats?: number;
}

export interface PosTripSearchResultDto {
  tripId: string;
  tripCode: string;
  routeId: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  arrivalTime: string;
  fromStationId: string;
  fromStationName: string;
  toStationId: string;
  toStationName: string;
  fromStopOrder: number;
  toStopOrder: number;
  fareClass: FareClass;
  vehicleModelSnapshot?: string;
  seatLayout: string;
  totalSeats: number;
  availableSeatsCount: number;
  unitBasePrice: number;
  seasonalMultiplier: number;
  appliedSeasonLabel?: string;
  effectiveSeatPrice: number;
  serviceFeePercent: number;
}

export interface PosSeatMapDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  arrivalTime: string;
  fromStationId: string;
  fromStationName: string;
  toStationId: string;
  toStationName: string;
  fromStopOrder: number;
  toStopOrder: number;
  fareClass: FareClass;
  vehicleModelSnapshot?: string;
  seatLayout: string;
  totalSeats: number;
  availableSeatsCount: number;
  occupiedSeatNumbers: string[];
  availableSeatNumbers: string[];
  unitSeatPrice: number;
  serviceFeePercent: number;
  appliedSeasonLabel?: string;
}

export interface PosPricePreviewInputDto {
  outboundTripId: string;
  outboundFromStationId: string;
  outboundToStationId: string;
  outboundSeatCount: number;
  returnTripId?: string;
  returnFromStationId?: string;
  returnToStationId?: string;
  returnSeatCount?: number;
}

export interface PosPricePreviewDto {
  outboundUnitSeatPrice: number;
  outboundTotalPrice: number;
  returnUnitSeatPrice?: number;
  returnTotalPrice?: number;
  basePrice: number;
  serviceFeePercent: number;
  serviceFeeAmount: number;
  totalAmount: number;
  activeRefundPolicy: RefundPolicyDto;
}

export interface PosPassengerInputDto {
  passengerName: string;
  idNumber: string;
  phone?: string;
  seatNumber: string;
}

export interface IssuePosTicketDto {
  tripType: TripBookingType;
  bookerPhone: string;
  outboundTripId: string;
  outboundFromStationId: string;
  outboundToStationId: string;
  outboundPassengers: PosPassengerInputDto[];
  returnTripId?: string;
  returnFromStationId?: string;
  returnToStationId?: string;
  returnPassengers?: PosPassengerInputDto[];
  paymentMethod: PaymentMethod;
  cardLast4?: string;
}

// Bookings DTOs
export interface GetBookingsInputDto extends PagedAndSortedResultRequestDto {
  filter?: string;
  status?: BookingStatus;
}

export interface BookingListDto {
  id: string;
  pnr: string;
  tripType: TripBookingType;
  bookerPhone: string;
  primaryPassengerName: string;
  outboundTripCode: string;
  outboundRouteName: string;
  outboundTripDate: string;
  outboundDepartureTime: string;
  outboundFromStationName: string;
  outboundToStationName: string;
  returnTripCode?: string;
  returnRouteName?: string;
  returnTripDate?: string;
  returnDepartureTime?: string;
  seatNumbers: string[];
  totalAmount: number;
  paymentMethod: PaymentMethod;
  status: BookingStatus;
  modificationCount: number;
  creationTime: string;
}

export interface BookingPassengerDto {
  id: string;
  legType: BookingLegType;
  passengerName: string;
  idNumber: string;
  phone?: string;
  seatNumber: string;
  seatPrice: number;
}

export interface BookingDetailDto {
  id: string;
  pnr: string;
  tripType: TripBookingType;
  bookerPhone: string;
  primaryPassengerName: string;
  outboundTripId: string;
  outboundTripCode: string;
  outboundRouteName: string;
  outboundTripDate: string;
  outboundDepartureTime: string;
  outboundArrivalTime?: string;
  outboundFromStationId: string;
  outboundFromStationName: string;
  outboundToStationId: string;
  outboundToStationName: string;
  outboundFromStopOrder: number;
  outboundToStopOrder: number;
  outboundPrice: number;
  returnTripId?: string;
  returnTripCode?: string;
  returnRouteName?: string;
  returnTripDate?: string;
  returnDepartureTime?: string;
  returnArrivalTime?: string;
  returnFromStationId?: string;
  returnFromStationName?: string;
  returnToStationId?: string;
  returnToStationName?: string;
  returnFromStopOrder?: number;
  returnToStopOrder?: number;
  returnPrice?: number;
  baseAmount: number;
  serviceFeePercent: number;
  serviceFeeAmount: number;
  totalAmount: number;
  paymentMethod: PaymentMethod;
  cardLast4?: string;
  status: BookingStatus;
  modificationCount: number;
  cancelledAt?: string;
  refundPercent?: number;
  refundAmount?: number;
  cancellationFee?: number;
  cancellationReason?: string;
  passengers: BookingPassengerDto[];
  activeRefundPolicy?: RefundPolicyDto;
  creationTime: string;
}

export interface CancellationPreviewDto {
  bookingId: string;
  pnr: string;
  paidAmount: number;
  refundPercent: number;
  refundAmount: number;
  cancellationFee: number;
  isWithinFreeWindow: boolean;
}

export interface CancelBookingDto {
  reason?: string;
}

export interface AlternativeTripOptionDto {
  tripId: string;
  tripCode: string;
  routeName: string;
  tripDate: string;
  departureTime: string;
  arrivalTime: string;
  fareClass: FareClass;
  totalSeats: number;
  availableSeatsCount: number;
  seatLayout: string;
  effectiveSeatPrice: number;
  occupiedSeatNumbers: string[];
  availableSeatNumbers: string[];
}

export interface BookingModificationOptionsDto {
  bookingId: string;
  pnr: string;
  isAllowed: boolean;
  denialReason?: string;
  modificationFee: number;
  allowSeatChange: boolean;
  allowDateChange: boolean;
  existingModifications: number;
  maxModifications: number;
  cutoffHours: number;
  currentOutboundTripId: string;
  currentOutboundSeats: string[];
  currentTotalSeats: number;
  currentSeatLayout: string;
  currentOccupiedSeats: string[];
  currentAvailableSeats: string[];
  alternativeTrips: AlternativeTripOptionDto[];
}

export interface ModifyBookingDto {
  targetTripId?: string;
  newSeats: string[];
}

// Rental Requests / Quotes DTOs
export interface RentalRequestStopDto {
  id: string;
  stopOrder: number;
  name: string;
  durationMinutes: number;
}

export interface RentalQuoteDto {
  id: string;
  rentalRequestId: string;
  vehicleId: string;
  vehicleModelSnapshot: string;
  vehiclePlateSnapshot: string;
  totalPrice: number;
  includedServices: string[];
  validUntil?: string;
  notes?: string;
  status: QuoteStatus;
  creationTime: string;
}

export interface RentalRequestDto {
  id: string;
  requestCode: string;
  customerName: string;
  customerPhone?: string;
  status: RfqStatus;
  purpose: RfqPurpose;
  busType: RentalBusType;
  passengerCount: number;
  startDate: string;
  durationDays: number;
  startTime: string;
  budgetMin: number;
  budgetMax: number;
  startPointName: string;
  endPointName: string;
  stopPoints: RentalRequestStopDto[];
  quotes: RentalQuoteDto[];
  creationTime: string;
}

export interface SubmitRentalQuoteDto {
  vehicleId: string;
  totalPrice: number;
  includedServices: string[];
  validUntil?: string;
  notes?: string;
}
