using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Operations.Trips;
using Volo.Abp.Application.Services;

namespace TransFlow.Pricing.RoutePricing;

public interface IRoutePricingAppService : IApplicationService
{
    Task<List<RoutePricingLookupDto>> GetRoutesLookupAsync();
    Task<RoutePricingMatrixDto> GetByRouteAsync(Guid routeId);
    Task<RoutePricingMatrixDto> AutoGenerateAsync(AutoGeneratePricingDto input);
    Task<RoutePricingMatrixDto> SaveMatrixAsync(SavePricingMatrixDto input);
    Task<RoutePricingMatrixDto> ActivateAsync(Guid routeId);
    Task<RoutePricingMatrixDto> ApplyBulkAdjustmentAsync(BulkAdjustPricingDto input);
    Task<PricingPreviewDto> GetPreviewAsync(Guid routeId, Guid? seasonalFactorId = null, List<FareClass>? classes = null);
}
