using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace TransFlow.Pricing.Refunds;

public interface IRefundPolicyAppService : IApplicationService
{
    Task<RefundPolicyDto> GetActivePolicyAsync();
    Task<RefundPolicyDto> SaveAndActivateAsync(SaveRefundPolicyDto input);
    Task<RefundCalculationDto> CalculateRefundAsync(CalculateRefundInputDto input);
}
