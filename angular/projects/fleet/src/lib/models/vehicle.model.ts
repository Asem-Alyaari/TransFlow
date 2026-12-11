import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export enum VehicleStatus {
  Available = 0,
  OnTrip = 1,
  Maintenance = 2,
}

export interface VehicleDto {
  id: string;
  vehicleNumber: string;
  name: string;
  foreignName?: string;
  vehicleGroupId?: string;
  vehicleGroupName?: string;
  vehicleTypeName?: string;
  plateNumber: string;
  type: string;
  model?: string;
  capacity: number;
  maxCargoWeightKg: number;
  status: VehicleStatus;
  description?: string;
  foreignDescription?: string;
  odometer: number;
  adminNumber?: string;
  manufactureYear: number;
  statusDescription?: string;
  foreignStatusDescription?: string;
  costCenter?: string;
  licenseExpiry?: string;
  primaryDefaultDriverId?: string;
  primaryDefaultDriverName?: string;
  secondaryDefaultDriverId?: string;
  secondaryDefaultDriverName?: string;
  seatLayoutJson?: string;
  steeringOnLeft?: boolean;
  decksCount?: number;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface CreateUpdateVehicleDto {
  vehicleNumber: string;
  name: string;
  foreignName?: string;
  vehicleGroupId: string;
  description?: string;
  foreignDescription?: string;
  model: string;
  odometer: number;
  plateNumber: string;
  adminNumber?: string;
  manufactureYear: number;
  status: VehicleStatus;
  statusDescription?: string;
  foreignStatusDescription?: string;
  costCenter?: string;
  maxCargoWeightKg?: number;
  licenseExpiry?: string;
  primaryDefaultDriverId?: string;
  secondaryDefaultDriverId?: string;
}

export interface UpdateVehicleStatusDto {
  status: VehicleStatus;
}

export interface GetVehiclesInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  status?: VehicleStatus;
  type?: string;
  vehicleGroupId?: string;
}
