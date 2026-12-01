import {makeEnvironmentProviders} from '@angular/core';
import { FLEET_ROUTE_PROVIDERS } from './providers/route.provider';

export function provideFleetConfig() {
  return makeEnvironmentProviders([FLEET_ROUTE_PROVIDERS])
}
