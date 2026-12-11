import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface VehicleTypeDto {
  id: string;
  name: string;
  foreignName?: string;
  description?: string;
  foreignDescription?: string;
  isActive: boolean;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface CreateUpdateVehicleTypeDto {
  name: string;
  foreignName?: string;
  description?: string;
  foreignDescription?: string;
  isActive: boolean;
}

export interface GetVehicleTypesInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  isActive?: boolean;
}

export interface VehicleTypeLookupDto {
  id: string;
  name: string;
  foreignName?: string;
}
