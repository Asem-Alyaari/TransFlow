import { makeEnvironmentProviders } from '@angular/core';
import { CARGO_ROUTE_PROVIDERS } from './providers/route.provider';

export function provideCargoConfig() {
  return makeEnvironmentProviders([CARGO_ROUTE_PROVIDERS]);
}
