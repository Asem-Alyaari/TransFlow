import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface VehicleServiceDto {
  id: string;
  name: string;
  foreignName?: string;
  icon?: string;
  description?: string;
  foreignDescription?: string;
  isActive: boolean;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface CreateUpdateVehicleServiceDto {
  name: string;
  foreignName?: string;
  icon?: string;
  description?: string;
  foreignDescription?: string;
  isActive: boolean;
}

export interface GetVehicleServicesInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  isActive?: boolean;
}

export interface VehicleServiceLookupDto {
  id: string;
  name: string;
  foreignName?: string;
  icon?: string;
  description?: string;
  foreignDescription?: string;
}
