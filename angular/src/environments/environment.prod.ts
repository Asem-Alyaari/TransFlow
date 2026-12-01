import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: true,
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
    requireHttps: true
  },
  apis: {
    default: {
      url: 'https://localhost:44357',
      rootNamespace: 'TransFlow',
    },
  },
} as Environment;
