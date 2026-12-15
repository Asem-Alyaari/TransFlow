using Volo.Abp.Application.Dtos;

namespace TransFlow.Setup.PricingTiers;

public class GetPricingTiersInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public bool? IsCurrent { get; set; }
    public bool? IsActive { get; set; }
}
