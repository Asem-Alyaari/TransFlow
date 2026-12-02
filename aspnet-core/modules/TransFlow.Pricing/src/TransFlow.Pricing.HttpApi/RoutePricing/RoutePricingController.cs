using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Operations.Trips;
using Volo.Abp;

namespace TransFlow.Pricing.RoutePricing;

[Area(PricingRemoteServiceConsts.ModuleName)]
[RemoteService(Name = PricingRemoteServiceConsts.RemoteServiceName)]
[Route("api/pricing/routes")]
public class RoutePricingController : PricingController, IRoutePricingAppService
{
    private readonly IRoutePricingAppService _routePricingAppService;

    public RoutePricingController(IRoutePricingAppService routePricingAppService)
    {
        _routePricingAppService = routePricingAppService;
    }

    [HttpGet]
    [Route("lookup")]
    public Task<List<RoutePricingLookupDto>> GetRoutesLookupAsync()
        => _routePricingAppService.GetRoutesLookupAsync();

    [HttpGet]
    [Route("{routeId}")]
    public Task<RoutePricingMatrixDto> GetByRouteAsync(Guid routeId)
        => _routePricingAppService.GetByRouteAsync(routeId);

    [HttpPost]
    [Route("auto-generate")]
    public Task<RoutePricingMatrixDto> AutoGenerateAsync(AutoGeneratePricingDto input)
        => _routePricingAppService.AutoGenerateAsync(input);

    [HttpPut]
    [Route("save-matrix")]
    public Task<RoutePricingMatrixDto> SaveMatrixAsync(SavePricingMatrixDto input)
        => _routePricingAppService.SaveMatrixAsync(input);

    [HttpPost]
    [Route("{routeId}/activate")]
    public Task<RoutePricingMatrixDto> ActivateAsync(Guid routeId)
        => _routePricingAppService.ActivateAsync(routeId);

    [HttpPost]
    [Route("bulk-adjust")]
    public Task<RoutePricingMatrixDto> ApplyBulkAdjustmentAsync(BulkAdjustPricingDto input)
        => _routePricingAppService.ApplyBulkAdjustmentAsync(input);

    [HttpGet]
    [Route("{routeId}/preview")]
    public Task<PricingPreviewDto> GetPreviewAsync(
        Guid routeId,
        [FromQuery] Guid? seasonalFactorId = null,
        [FromQuery] List<FareClass>? classes = null)
        => _routePricingAppService.GetPreviewAsync(routeId, seasonalFactorId, classes);
}
