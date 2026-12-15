import {
  withValidationBluePrint,
  provideAbpThemeShared,
  provideLogo,
  withEnvironmentOptions,
} from '@abp/ng.theme.shared';
import { ApplicationConfig, DOCUMENT, inject, provideAppInitializer } from '@angular/core';
import { Direction, Directionality } from '@angular/cdk/bidi';
import { OverlayContainer } from '@angular/cdk/overlay';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideRouter } from '@angular/router';
import { DocumentDirHandlerService } from '@abp/ng.theme.shared';
import { NzConfigService } from 'ng-zorro-antd/core/config';
import { ar_EG, en_US, NzI18nService, provideNzI18n } from 'ng-zorro-antd/i18n';
import { provideNzIcons } from 'ng-zorro-antd/icon';
import {
  AppstoreOutline,
  ArrowLeftOutline,
  ArrowRightOutline,
  BarcodeOutline,
  BellOutline,
  BorderOuterOutline,
  CalendarOutline,
  CarOutline,
  CheckCircleFill,
  CheckCircleOutline,
  ClockCircleOutline,
  CloseCircleFill,
  CloseCircleOutline,
  ContainerOutline,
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
  InboxOutline,
  InfoCircleFill,
  InfoCircleOutline,
  PlayCircleOutline,
  PlusOutline,
  PoweroffOutline,
  PrinterOutline,
  ReloadOutline,
  SafetyCertificateOutline,
  SearchOutline,
  SettingOutline,
  ShoppingCartOutline,
  StopOutline,
  SwapOutline,
  SyncOutline,
  TagOutline,
  TagsOutline,
  TeamOutline,
  TruckOutline,
  UnorderedListOutline,
  UserOutline,
  WalletOutline,
  WarningOutline,
} from '@ant-design/icons-angular/icons';
import { provideBookingsConfig } from '@trans-flow/bookings/config';
import { provideCargoConfig } from '@trans-flow/cargo/config';
import { provideFleetConfig } from '@trans-flow/fleet/config';
import { provideOperationsConfig } from '@trans-flow/operations/config';
import { providePricingConfig } from '@trans-flow/pricing/config';
import { provideSetupConfig } from '@trans-flow/setup/config';

import { appRoutes } from './app.routes';
import { APP_ROUTE_PROVIDER } from './route.provider';
import { LocalizationService, provideAbpCore, ReplaceableComponentsService, withOptions } from '@abp/ng.core';
import { environment } from '../environments/environment';
import { registerLocaleForEsBuild } from '@abp/ng.core/locale';
import { provideAbpOAuth } from '@abp/ng.oauth';
import { provideSettingManagementConfig } from '@abp/ng.setting-management/config';
import { provideAccountConfig } from '@abp/ng.account/config';
import { provideIdentityConfig } from '@abp/ng.identity/config';
import { provideTenantManagementConfig } from '@abp/ng.tenant-management/config';
import { provideFeatureManagementConfig } from '@abp/ng.feature-management';
import { eThemeLeptonXComponents, provideThemeLeptonX } from '@abp/ng.theme.lepton-x';
import { provideSideMenuLayout } from '@abp/ng.theme.lepton-x/layouts';
import { LogoComponent } from './layout/logo/logo.component';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(appRoutes),
    provideAnimationsAsync(),
    provideNzI18n(en_US),
    provideNzIcons([
      AppstoreOutline,
      BorderOuterOutline,
      TagsOutline,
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
      BarcodeOutline,
      ContainerOutline,
      InboxOutline,
      SettingOutline,
      TagOutline,
      TruckOutline,
      UnorderedListOutline,
    ]),
    provideBookingsConfig(),
    provideCargoConfig(),
    provideFleetConfig(),
    provideOperationsConfig(),
    providePricingConfig(),
    provideSetupConfig(),
    APP_ROUTE_PROVIDER,
    provideAbpCore(
      withOptions({
        environment,
        registerLocaleFn: registerLocaleForEsBuild(),
      }),
    ),
    provideThemeLeptonX(),
    provideSideMenuLayout(),
    provideAppInitializer(() => {
      const replaceableComponents = inject(ReplaceableComponentsService);
      replaceableComponents.add({
        key: eThemeLeptonXComponents.Logo,
        component: LogoComponent,
      });
    }),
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
    provideAppInitializer(() => {
      const localization = inject(LocalizationService);
      const docDir = inject(DocumentDirHandlerService);
      const directionality = inject(Directionality);
      const nzConfigService = inject(NzConfigService);
      const nzI18nService = inject(NzI18nService);
      const overlayContainer = inject(OverlayContainer);
      const doc = inject(DOCUMENT);

      const syncDirection = (dir: Direction) => {
        if (directionality.valueSignal() !== dir) {
          directionality.valueSignal.set(dir);
          directionality.change.emit(dir);
        }
        nzConfigService.set('modal', { nzDirection: dir });
        nzConfigService.set('drawer', { nzDirection: dir });
        nzConfigService.set('message', { nzDirection: dir });
        nzConfigService.set('notification', { nzDirection: dir });
        overlayContainer.getContainerElement().dir = dir;
      };

      docDir.dir$.subscribe(dir => syncDirection(dir));
      localization.currentLang$.subscribe(lang => {
        if (lang) {
          doc.documentElement.lang = lang;
        }
        nzI18nService.setLocale(lang?.startsWith('ar') ? ar_EG : en_US);
      });
    }),
  ],
};
