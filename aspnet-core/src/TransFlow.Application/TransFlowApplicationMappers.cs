using System.Collections.Generic;
using Riok.Mapperly.Abstractions;
using TransFlow.Setup.Currencies;
using TransFlow.Setup.PricingTiers;
using Volo.Abp.Mapperly;

namespace TransFlow;

[Mapper]
public partial class TransFlowApplicationMappers
{
    public partial PricingTierDto MapToDto(PricingTier source);

    public partial List<PricingTierDto> MapToDtoList(List<PricingTier> source);

    public partial CurrencyDto MapToDto(Currency source);

    public partial List<CurrencyDto> MapToDtoList(List<Currency> source);
}
