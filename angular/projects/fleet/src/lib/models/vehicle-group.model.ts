import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export type SeatCellType = 'Seat' | 'Aisle' | 'Empty' | 'Door' | 'Driver';

export interface SeatDeckDefinition {
  deckIndex: number;
  rows: number;
  columns: number;
}

export interface SeatCellDefinition {
  deckIndex: number;
  row: number;
  col: number;
  cellType: SeatCellType;
  seatLabel?: string | null;
}

export interface SeatLayoutDocument {
  version: number;
  steeringOnLeft: boolean;
  decksCount: number;
  autoNumberSeats: boolean;
  alphanumericNumbering: boolean;
  decks: SeatDeckDefinition[];
  cells: SeatCellDefinition[];
}

export interface VehicleGroupServiceDto {
  id: string;
  vehicleServiceId: string;
  serviceName: string;
  serviceForeignName?: string;
  serviceIcon?: string;
  serviceDescription?: string;
  amountOrPercent?: number | null;
  isPercentage: boolean;
  currency?: string | null;
  notes?: string | null;
}

export interface CreateUpdateVehicleGroupServiceDto {
  vehicleServiceId: string;
  amountOrPercent?: number | null;
  isPercentage: boolean;
  currency?: string | null;
  notes?: string | null;
}

export interface VehicleGroupListDto {
  id: string;
  vehicleTypeId: string;
  vehicleTypeName: string;
  name: string;
  foreignName?: string;
  isActive: boolean;
  steeringOnLeft: boolean;
  decksCount: number;
  totalSeats: number;
  servicesCount: number;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface VehicleGroupDto {
  id: string;
  vehicleTypeId: string;
  vehicleTypeName: string;
  name: string;
  foreignName?: string;
  isActive: boolean;
  steeringOnLeft: boolean;
  decksCount: number;
  autoNumberSeats: boolean;
  alphanumericNumbering: boolean;
  totalSeats: number;
  seatLayoutJson: string;
  services: VehicleGroupServiceDto[];
  creationTime?: string;
  lastModificationTime?: string;
}

export interface CreateUpdateVehicleGroupDto {
  vehicleTypeId: string;
  name: string;
  foreignName?: string;
  isActive: boolean;
  steeringOnLeft: boolean;
  decksCount: number;
  autoNumberSeats: boolean;
  alphanumericNumbering: boolean;
  seatLayoutJson: string;
  services: CreateUpdateVehicleGroupServiceDto[];
}

export interface GetVehicleGroupsInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  vehicleTypeId?: string;
  isActive?: boolean;
}

export interface VehicleGroupLookupDto {
  id: string;
  name: string;
  foreignName?: string;
  vehicleTypeId: string;
  vehicleTypeName: string;
  totalSeats: number;
  decksCount: number;
}
