import { makeEnvironmentProviders } from '@angular/core';
import { BOOKINGS_ROUTE_PROVIDERS } from './providers/route.provider';

export function provideBookingsConfig() {
  return makeEnvironmentProviders([BOOKINGS_ROUTE_PROVIDERS]);
}
