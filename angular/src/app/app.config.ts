import {
  withValidationBluePrint,
  provideAbpThemeShared,
  provideLogo,
  withEnvironmentOptions,
} from '@abp/ng.theme.shared';
import { ApplicationConfig } from '@angular/core';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideRouter } from '@angular/router';
import { en_US, provideNzI18n } from 'ng-zorro-antd/i18n';
import { provideNzIcons } from 'ng-zorro-antd/icon';
import {
  ArrowLeftOutline,
  ArrowRightOutline,
  BellOutline,
  CalendarOutline,
  CarOutline,
  CheckCircleFill,
  CheckCircleOutline,
  ClockCircleOutline,
  CloseCircleFill,
  CloseCircleOutline,
  CopyOutline,
  CreditCardOutline,
  DashboardOutline,
  DeleteOutline,
  DollarOutline,
  EditOutline,
  EnvironmentOutline,
  ExclamationCircleFill,
  ExclamationCircleOutline,
  EyeOutline,
  FileTextOutline,
  InfoCircleFill,
  InfoCircleOutline,
  PlayCircleOutline,
  PlusOutline,
  PoweroffOutline,
  PrinterOutline,
  ReloadOutline,
  SafetyCertificateOutline,
  SearchOutline,
  ShoppingCartOutline,
  StopOutline,
  SwapOutline,
  SyncOutline,
  TeamOutline,
  UserOutline,
  WalletOutline,
  WarningOutline,
} from '@ant-design/icons-angular/icons';
import { provideBookingsConfig } from '@trans-flow/bookings/config';
import { provideFleetConfig } from '@trans-flow/fleet/config';
import { provideOperationsConfig } from '@trans-flow/operations/config';
import { providePricingConfig } from '@trans-flow/pricing/config';

import { appRoutes } from './app.routes';
import { APP_ROUTE_PROVIDER } from './route.provider';
import { provideAbpCore, withOptions } from '@abp/ng.core';
import { environment } from '../environments/environment';
import { registerLocaleForEsBuild } from '@abp/ng.core/locale';
import { provideAbpOAuth } from '@abp/ng.oauth';
import { provideSettingManagementConfig } from '@abp/ng.setting-management/config';
import { provideAccountConfig } from '@abp/ng.account/config';
import { provideIdentityConfig } from '@abp/ng.identity/config';
import { provideTenantManagementConfig } from '@abp/ng.tenant-management/config';
import { provideFeatureManagementConfig } from '@abp/ng.feature-management';
import { provideThemeLeptonX } from '@abp/ng.theme.lepton-x';
import { provideSideMenuLayout } from '@abp/ng.theme.lepton-x/layouts';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(appRoutes),
    provideAnimationsAsync(),
    provideNzI18n(en_US),
    provideNzIcons([
      PlusOutline,
      SearchOutline,
      EditOutline,
      DeleteOutline,
      SwapOutline,
      CheckCircleOutline,
      StopOutline,
      EyeOutline,
      PlayCircleOutline,
      CloseCircleOutline,
      WarningOutline,
      PrinterOutline,
      EnvironmentOutline,
      ClockCircleOutline,
      CarOutline,
      UserOutline,
      CalendarOutline,
      TeamOutline,
      PoweroffOutline,
      ArrowLeftOutline,
      ArrowRightOutline,
      BellOutline,
      CheckCircleFill,
      CloseCircleFill,
      CopyOutline,
      CreditCardOutline,
      DashboardOutline,
      DollarOutline,
      ExclamationCircleFill,
      ExclamationCircleOutline,
      FileTextOutline,
      InfoCircleFill,
      InfoCircleOutline,
      ReloadOutline,
      SafetyCertificateOutline,
      ShoppingCartOutline,
      SyncOutline,
      WalletOutline,
    ]),
    provideBookingsConfig(),
    provideFleetConfig(),
    provideOperationsConfig(),
    providePricingConfig(),
    APP_ROUTE_PROVIDER,
    provideAbpCore(
      withOptions({
        environment,
        registerLocaleFn: registerLocaleForEsBuild(),
      }),
    ),
    provideThemeLeptonX(),
    provideSideMenuLayout(),
    provideAbpOAuth(),
    provideSettingManagementConfig(),
    provideAccountConfig(),
    provideIdentityConfig(),
    provideTenantManagementConfig(),
    provideFeatureManagementConfig(),
    provideLogo(withEnvironmentOptions(environment)),
    provideAbpThemeShared(
      withValidationBluePrint({
        wrongPassword: 'Please choose 1q2w3E*',
      }),
    ),
  ],
};
