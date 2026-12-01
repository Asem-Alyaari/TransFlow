import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export enum VehicleStatus {
  Available = 0,
  OnTrip = 1,
  Maintenance = 2,
}

export interface VehicleDto {
  id: string;
  plateNumber: string;
  type: string;
  capacity: number;
  status: VehicleStatus;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface CreateUpdateVehicleDto {
  plateNumber: string;
  type: string;
  capacity: number;
  status: VehicleStatus;
}

export interface UpdateVehicleStatusDto {
  status: VehicleStatus;
}

export interface GetVehiclesInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  status?: VehicleStatus;
  type?: string;
}
