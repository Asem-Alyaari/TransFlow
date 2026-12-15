import { makeEnvironmentProviders } from '@angular/core';
import { SETUP_ROUTE_PROVIDERS } from './providers/route.provider';

export function provideSetupConfig() {
  return makeEnvironmentProviders([SETUP_ROUTE_PROVIDERS]);
}
