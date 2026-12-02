using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace TransFlow.Pricing.Refunds;

[Area(PricingRemoteServiceConsts.ModuleName)]
[RemoteService(Name = PricingRemoteServiceConsts.RemoteServiceName)]
[Route("api/pricing/refund-policies")]
public class RefundPolicyController : PricingController, IRefundPolicyAppService
{
    private readonly IRefundPolicyAppService _refundPolicyAppService;

    public RefundPolicyController(IRefundPolicyAppService refundPolicyAppService)
    {
        _refundPolicyAppService = refundPolicyAppService;
    }

    [HttpGet]
    [Route("active")]
    public Task<RefundPolicyDto> GetActivePolicyAsync()
        => _refundPolicyAppService.GetActivePolicyAsync();

    [HttpPut]
    [Route("save-and-activate")]
    public Task<RefundPolicyDto> SaveAndActivateAsync(SaveRefundPolicyDto input)
        => _refundPolicyAppService.SaveAndActivateAsync(input);

    [HttpPost]
    [Route("calculate")]
    public Task<RefundCalculationDto> CalculateRefundAsync(CalculateRefundInputDto input)
        => _refundPolicyAppService.CalculateRefundAsync(input);
}
