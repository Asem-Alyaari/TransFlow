import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'TransFlow',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44357/',
    redirectUri: baseUrl,
    clientId: 'TransFlow_App',
    responseType: 'code',
    scope: 'offline_access TransFlow',
    requireHttps: true,
  },
  apis: {
    Fleet: {
      rootNamespace: 'TransFlow.Fleet',
    },
    Operations: {
      rootNamespace: 'TransFlow.Operations',
    },
    Pricing: {
      rootNamespace: 'TransFlow.Pricing',
    },
    Bookings: {
      rootNamespace: 'TransFlow.Bookings',
    },
    Cargo: {
      rootNamespace: 'TransFlow.Cargo',
    },
    TransFlow: {
      url: 'https://localhost:44357',
      rootNamespace: 'TransFlow',
    },
    default: {
      url: 'https://localhost:44357',
      rootNamespace: 'TransFlow',
    },
  },
} as Environment;
