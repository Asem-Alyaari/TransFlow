using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Bookings.Bookings;
using TransFlow.Operations.Stations;
using Volo.Abp;

namespace TransFlow.Bookings.Pos;

[Area(BookingsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = BookingsRemoteServiceConsts.RemoteServiceName)]
[Route("api/bookings/pos")]
public class PosController : BookingsController, IPosAppService
{
    private readonly IPosAppService _posAppService;

    public PosController(IPosAppService posAppService)
    {
        _posAppService = posAppService;
    }

    [HttpGet]
    [Route("stations-lookup")]
    public Task<List<StationLookupDto>> GetStationsLookupAsync()
        => _posAppService.GetStationsLookupAsync();

    [HttpGet]
    [Route("search-trips")]
    public Task<List<PosTripSearchResultDto>> SearchTripsAsync([FromQuery] PosTripSearchInputDto input)
        => _posAppService.SearchTripsAsync(input);

    [HttpGet]
    [Route("seat-map")]
    public Task<PosSeatMapDto> GetSeatMapAsync(
        [FromQuery] Guid tripId,
        [FromQuery] Guid fromStationId,
        [FromQuery] Guid toStationId)
        => _posAppService.GetSeatMapAsync(tripId, fromStationId, toStationId);

    [HttpPost]
    [Route("preview-price")]
    public Task<PosPricePreviewDto> PreviewPriceAsync(PosPricePreviewInputDto input)
        => _posAppService.PreviewPriceAsync(input);

    [HttpPost]
    [Route("issue")]
    public Task<BookingDetailDto> IssueTicketAsync(IssuePosTicketDto input)
        => _posAppService.IssueTicketAsync(input);
}
