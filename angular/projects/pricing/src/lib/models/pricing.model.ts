import { FareClass, RouteStopDto } from '@trans-flow/operations';

export { FareClass, RouteStopDto };

export enum ModificationFeeType {
  Fixed = 0,
  Percent = 1,
}

export const ALLOWED_SEASON_ICONS: readonly string[] = [
  '☀️',
  '🌙',
  '🎄',
  '❄️',
  '🌧️',
  '🏖️',
  '🔥',
  '⭐',
  '🎉',
  '🏷️',
];

export const FARE_CLASS_META: Record<
  FareClass,
  { labelKey: string; shortLabelKey: string; color: string; defaultRate: number }
> = {
  [FareClass.Standard]: {
    labelKey: 'Pricing::Enum:FareClass.0',
    shortLabelKey: 'Pricing::Enum:FareClassShort.0',
    color: 'blue',
    defaultRate: 1.0,
  },
  [FareClass.FirstClass]: {
    labelKey: 'Pricing::Enum:FareClass.1',
    shortLabelKey: 'Pricing::Enum:FareClassShort.1',
    color: 'cyan',
    defaultRate: 1.4,
  },
  [FareClass.Vip]: {
    labelKey: 'Pricing::Enum:FareClass.2',
    shortLabelKey: 'Pricing::Enum:FareClassShort.2',
    color: 'gold',
    defaultRate: 1.8,
  },
};

export interface RoutePricingLookupDto {
  routeId: string;
  shortName: string;
  name: string;
  isActive: boolean;
  isPricingActivated: boolean;
  fareCount: number;
  stations: RouteStopDto[];
}

export interface SegmentFareDto {
  id: string;
  routeId: string;
  fromStationId: string;
  toStationId: string;
  fromStopOrder: number;
  toStopOrder: number;
  fareClass: FareClass;
  distanceKm: number;
  basePrice: number;
}

export interface PricingSummaryStatsDto {
  count: number;
  min: number;
  avg: number;
  max: number;
  currentMultiplier: number;
}

export interface RoutePricingMatrixDto {
  configId?: string;
  routeId: string;
  routeShortName: string;
  routeName: string;
  standardRatePerKm: number;
  firstClassRatePerKm: number;
  vipRatePerKm: number;
  enabledClasses: FareClass[];
  serviceFeePercent: number;
  isActivated: boolean;
  activatedAt?: string;
  stations: RouteStopDto[];
  fares: SegmentFareDto[];
  stats: PricingSummaryStatsDto;
}

export interface ClassRateInputDto {
  fareClass: FareClass;
  pricePerKm: number;
}

export interface AutoGeneratePricingDto {
  routeId: string;
  classes: ClassRateInputDto[];
  activate: boolean;
}

export interface SaveSegmentFareItemDto {
  fromStationId: string;
  toStationId: string;
  fareClass: FareClass;
  basePrice: number;
}

export interface SavePricingMatrixDto {
  routeId: string;
  enabledClasses: FareClass[];
  standardRatePerKm?: number;
  firstClassRatePerKm?: number;
  vipRatePerKm?: number;
  fares: SaveSegmentFareItemDto[];
  activate: boolean;
}

export interface BulkAdjustPricingDto {
  routeId: string;
  deltaPercent: number;
  classes?: FareClass[];
}

export interface PreviewSegmentFareDto {
  fromStationId: string;
  toStationId: string;
  fromStopOrder: number;
  toStopOrder: number;
  fareClass: FareClass;
  distanceKm: number;
  basePrice: number;
  effectivePrice: number;
}

export interface PricingPreviewDto {
  routeId: string;
  routeName: string;
  seasonalFactorId?: string;
  seasonLabel?: string;
  multiplier: number;
  stations: RouteStopDto[];
  fares: PreviewSegmentFareDto[];
  stats: PricingSummaryStatsDto;
}

export interface SeasonalFactorDto {
  id: string;
  code: string;
  label: string;
  icon: string;
  multiplier: number;
  startTime?: string;
  endTime?: string;
  isActive: boolean;
}

export interface CreateUpdateSeasonalFactorDto {
  code?: string;
  label: string;
  icon: string;
  multiplier: number;
  startTime?: string;
  endTime?: string;
  isActive: boolean;
}

export interface RefundTierDto {
  id: string;
  hoursBeforeDeparture: number;
  refundPercent: number;
}

export interface RefundPolicyDto {
  id: string;
  name: string;
  isActive: boolean;
  freeWindowMinutes: number;
  allowDateChange: boolean;
  allowSeatChange: boolean;
  modFeeType: ModificationFeeType;
  modFeeValue: number;
  maxMods: number;
  cutoffHours: number;
  noShowPercent: number;
  tiers: RefundTierDto[];
}

export interface SaveRefundTierItemDto {
  id?: string;
  hoursBeforeDeparture: number;
  refundPercent: number;
}

export interface SaveRefundPolicyDto {
  name: string;
  freeWindowMinutes: number;
  allowDateChange: boolean;
  allowSeatChange: boolean;
  modFeeType: ModificationFeeType;
  modFeeValue: number;
  maxMods: number;
  cutoffHours: number;
  noShowPercent: number;
  tiers: SaveRefundTierItemDto[];
}

export interface CalculateRefundInputDto {
  ticketPrice: number;
  hoursBeforeDeparture: number;
  minutesSinceBooking?: number;
  isNoShow: boolean;
}

export interface RefundCalculationDto {
  refundPercent: number;
  refundAmount: number;
  cancellationFee: number;
  isWithinFreeWindow: boolean;
}
