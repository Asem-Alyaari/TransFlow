import { LocalizationPipe } from '@abp/ng.core';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-logo',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, LocalizationPipe],
  template: `
    <a routerLink="/" class="tf-brand-link">
      <span class="tf-brand-badge" aria-hidden="true">
        <i class="fas fa-bus"></i>
      </span>
      <span class="tf-brand-text hidden-in-hover-trigger">
        <span class="tf-brand-title">{{ '::AppName' | abpLocalization }}</span>
        <span class="tf-brand-subtitle">{{ '::Sidebar:Subtitle' | abpLocalization }}</span>
      </span>
    </a>
  `,
})
export class LogoComponent {}
