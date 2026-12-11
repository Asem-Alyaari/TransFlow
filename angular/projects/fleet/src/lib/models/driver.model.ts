import type { PagedAndSortedResultRequestDto } from '@abp/ng.core';

export enum DriverStatus {
  Active = 0,
  Inactive = 1,
}

export interface DriverDto {
  id: string;
  name: string;
  phoneNumber: string;
  licenseNumber: string;
  status: DriverStatus;
  creationTime?: string;
  lastModificationTime?: string;
}

export interface DriverLookupDto {
  id: string;
  name: string;
  phoneNumber: string;
  licenseNumber: string;
}

export interface CreateUpdateDriverDto {
  name: string;
  phoneNumber: string;
  licenseNumber: string;
  status: DriverStatus;
}

export interface UpdateDriverStatusDto {
  status: DriverStatus;
}

export interface GetDriversInput extends PagedAndSortedResultRequestDto {
  filter?: string;
  status?: DriverStatus;
}
