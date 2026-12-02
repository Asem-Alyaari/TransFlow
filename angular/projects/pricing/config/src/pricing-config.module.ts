import { makeEnvironmentProviders } from '@angular/core';
import { PRICING_ROUTE_PROVIDERS } from './providers/route.provider';

export function providePricingConfig() {
  return makeEnvironmentProviders([PRICING_ROUTE_PROVIDERS]);
}
