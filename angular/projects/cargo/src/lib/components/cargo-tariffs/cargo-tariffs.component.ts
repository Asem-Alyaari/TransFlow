import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LocalizationPipe, LocalizationService, PermissionDirective } from '@abp/ng.core';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzInputNumberModule } from 'ng-zorro-antd/input-number';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzTableModule } from 'ng-zorro-antd/table';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import {
  BaggagePolicyDto,
  FARE_CLASS_LABELS,
  PARCEL_CATEGORY_LABELS,
  ParcelTariffDto,
} from '../../models/cargo.model';
import { CargoTariffService } from '../../services/cargo-tariff.service';

@Component({
  selector: 'lib-cargo-tariffs',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    FormsModule,
    LocalizationPipe,
    PermissionDirective,
    NzButtonModule,
    NzIconModule,
    NzInputModule,
    NzInputNumberModule,
    NzSpinModule,
    NzSwitchModule,
    NzTableModule,
    NzTabsModule,
    NzTagModule,
  ],
  templateUrl: './cargo-tariffs.component.html',
})
export class CargoTariffsComponent implements OnInit {
  private readonly tariffService = inject(CargoTariffService);
  private readonly message = inject(NzMessageService);
  private readonly localization = inject(LocalizationService);
  private readonly cdr = inject(ChangeDetectorRef);

  readonly fareClassLabels = FARE_CLASS_LABELS;
  readonly categoryLabels = PARCEL_CATEGORY_LABELS;

  readonly loadingPolicies = signal(false);
  readonly loadingTariffs = signal(false);
  readonly policies = signal<BaggagePolicyDto[]>([]);
  readonly tariffs = signal<ParcelTariffDto[]>([]);
  readonly savingPolicyId = signal<string | null>(null);
  readonly savingTariffId = signal<string | null>(null);

  ngOnInit(): void {
    this.loadPolicies();
    this.loadTariffs();
  }

  loadPolicies(): void {
    this.loadingPolicies.set(true);
    this.tariffService.getBaggagePolicies().subscribe({
      next: items => {
        this.policies.set(items ?? []);
        this.loadingPolicies.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingPolicies.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  loadTariffs(): void {
    this.loadingTariffs.set(true);
    this.tariffService.getParcelTariffs().subscribe({
      next: items => {
        this.tariffs.set(items ?? []);
        this.loadingTariffs.set(false);
        this.cdr.markForCheck();
      },
      error: () => {
        this.loadingTariffs.set(false);
        this.cdr.markForCheck();
      },
    });
  }

  savePolicy(policy: BaggagePolicyDto): void {
    this.savingPolicyId.set(policy.id);
    this.tariffService
      .updateBaggagePolicy(policy.id, {
        freePiecesPerPassenger: policy.freePiecesPerPassenger,
        freeWeightKgPerPassenger: policy.freeWeightKgPerPassenger,
        maxWeightPerPieceKg: policy.maxWeightPerPieceKg,
        extraPieceFee: policy.extraPieceFee,
        extraKgFee: policy.extraKgFee,
        isActive: policy.isActive,
      })
      .subscribe({
        next: updated => {
          this.policies.update(list => list.map(p => (p.id === updated.id ? updated : p)));
          this.savingPolicyId.set(null);
          this.message.success(this.localization.instant('Cargo::Tariffs:PolicySavedSuccess'));
          this.cdr.markForCheck();
        },
        error: () => {
          this.savingPolicyId.set(null);
          this.cdr.markForCheck();
        },
      });
  }

  saveTariff(tariff: ParcelTariffDto): void {
    this.savingTariffId.set(tariff.id);
    this.tariffService
      .updateParcelTariff(tariff.id, {
        name: tariff.name,
        baseWeightKg: tariff.baseWeightKg,
        baseFee: tariff.baseFee,
        extraKgFee: tariff.extraKgFee,
        volumetricDivisor: tariff.volumetricDivisor,
        insuranceRatePercent: tariff.insuranceRatePercent,
        minInsuranceFee: tariff.minInsuranceFee,
        fragileSurcharge: tariff.fragileSurcharge,
        isActive: tariff.isActive,
      })
      .subscribe({
        next: updated => {
          this.tariffs.update(list => list.map(t => (t.id === updated.id ? updated : t)));
          this.savingTariffId.set(null);
          this.message.success(this.localization.instant('Cargo::Tariffs:TariffSavedSuccess'));
          this.cdr.markForCheck();
        },
        error: () => {
          this.savingTariffId.set(null);
          this.cdr.markForCheck();
        },
      });
  }
}
