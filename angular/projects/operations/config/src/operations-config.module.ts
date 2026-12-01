import {makeEnvironmentProviders} from '@angular/core';
import { OPERATIONS_ROUTE_PROVIDERS } from './providers/route.provider';

export function provideOperationsConfig() {
  return makeEnvironmentProviders([OPERATIONS_ROUTE_PROVIDERS])
}
