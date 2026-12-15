export interface PricingTierDto {
  id: string;
  name: string;
  foreignName?: string;
  isCurrent: boolean;
  isActive: boolean;
}

export interface CreatePricingTierDto {
  name: string;
  foreignName?: string;
  isCurrent: boolean;
  isActive: boolean;
}

export interface UpdatePricingTierDto {
  name: string;
  foreignName?: string;
}

export interface GetPricingTiersInput {
  filter?: string;
  isCurrent?: boolean;
  isActive?: boolean;
  skipCount: number;
  maxResultCount: number;
  sorting?: string;
}

export interface PricingTierLookupDto {
  id: string;
  name: string;
}

export interface CurrencyDto {
  id: string;
  name: string;
  foreignName?: string;
  standardCode: string;
  code: string;
  subunitName?: string;
  foreignSubunitName?: string;
  exchangeRate: number;
  maxExchangeRate: number;
  minExchangeRate: number;
  isActive: boolean;
}

export interface UpsertCurrencyDto {
  id?: string;
  name: string;
  foreignName?: string;
  standardCode: string;
  code: string;
  subunitName?: string;
  foreignSubunitName?: string;
  exchangeRate: number;
  maxExchangeRate: number;
  minExchangeRate: number;
  isActive: boolean;
}

export interface GetCurrenciesInput {
  filter?: string;
  skipCount: number;
  maxResultCount: number;
  sorting?: string;
}

export interface CurrencyCatalogDto {
  name: string;
  foreignName: string;
  standardCode: string;
  code: string;
  subunitName?: string;
  foreignSubunitName?: string;
}

export interface CurrencyLookupDto {
  id: string;
  name: string;
  code: string;
}

export interface CountryDto {
  id: string;
  name: string;
  foreignName?: string;
  standardCode: string;
  code: string;
  phoneCode: string;
  currencyId?: string;
  currencyName?: string;
  nationality?: string;
  foreignNationality?: string;
  isActive: boolean;
}

export interface UpsertCountryDto {
  id?: string;
  name: string;
  foreignName?: string;
  standardCode: string;
  code: string;
  phoneCode: string;
  currencyId?: string;
  nationality?: string;
  foreignNationality?: string;
  isActive: boolean;
}

export interface GetCountriesInput {
  filter?: string;
  skipCount: number;
  maxResultCount: number;
  sorting?: string;
}

export interface CountryCatalogDto {
  name: string;
  foreignName: string;
  standardCode: string;
  code: string;
  phoneCode: string;
  nationality?: string;
  foreignNationality?: string;
}

export interface CountryLookupDto {
  id: string;
  name: string;
  code: string;
}

export interface CityDto {
  id: string;
  countryId: string;
  countryName: string;
  name: string;
  foreignName?: string;
  standardCode?: string;
  code: string;
  phoneAreaCode?: string;
  latitude?: number;
  longitude?: number;
  isActive: boolean;
}

export interface UpsertCityDto {
  id?: string;
  countryId: string;
  name: string;
  foreignName?: string;
  standardCode?: string;
  code: string;
  phoneAreaCode?: string;
  latitude?: number;
  longitude?: number;
  isActive: boolean;
}

export interface CityCatalogDto {
  name: string;
  foreignName: string;
  standardCode?: string;
  code: string;
  phoneAreaCode?: string;
  latitude?: number;
  longitude?: number;
}

export interface CityLookupDto {
  id: string;
  name: string;
  code: string;
  countryId: string;
}

export interface GetCitiesInput {
  countryId?: string;
  filter?: string;
  skipCount: number;
  maxResultCount: number;
  sorting?: string;
}
