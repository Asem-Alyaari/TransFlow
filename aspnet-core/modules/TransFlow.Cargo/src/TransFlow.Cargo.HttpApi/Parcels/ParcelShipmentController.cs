using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Stations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Cargo.Parcels;

[Area(CargoRemoteServiceConsts.ModuleName)]
[RemoteService(Name = CargoRemoteServiceConsts.RemoteServiceName)]
[Route("api/cargo/parcels")]
public class ParcelShipmentController : CargoController, IParcelShipmentAppService
{
    private readonly IParcelShipmentAppService _parcelAppService;

    public ParcelShipmentController(IParcelShipmentAppService parcelAppService)
    {
        _parcelAppService = parcelAppService;
    }

    [HttpGet]
    [Route("stations-lookup")]
    public Task<List<StationLookupDto>> GetStationsLookupAsync()
        => _parcelAppService.GetStationsLookupAsync();

    [HttpGet]
    public Task<PagedResultDto<ParcelShipmentListDto>> GetListAsync([FromQuery] GetParcelsInputDto input)
        => _parcelAppService.GetListAsync(input);

    [HttpGet]
    [Route("{id}")]
    public Task<ParcelShipmentDetailDto> GetAsync(Guid id)
        => _parcelAppService.GetAsync(id);

    [HttpPost]
    public Task<ParcelShipmentDetailDto> CreateAsync(CreateParcelShipmentDto input)
        => _parcelAppService.CreateAsync(input);

    [HttpGet]
    [Route("{parcelId}/available-trips")]
    public Task<List<AvailableTripForCargoDto>> GetAvailableTripsAsync(Guid parcelId)
        => _parcelAppService.GetAvailableTripsAsync(parcelId);

    [HttpPost]
    [Route("{parcelId}/assign-trip")]
    public Task<ParcelShipmentDetailDto> AssignToTripAsync(Guid parcelId, AssignParcelToTripDto input)
        => _parcelAppService.AssignToTripAsync(parcelId, input);

    [HttpPost]
    [Route("{parcelId}/unassign-trip")]
    public Task<ParcelShipmentDetailDto> UnassignFromTripAsync(Guid parcelId)
        => _parcelAppService.UnassignFromTripAsync(parcelId);

    [HttpPost]
    [Route("{parcelId}/mark-in-transit")]
    public Task<ParcelShipmentDetailDto> MarkInTransitAsync(Guid parcelId)
        => _parcelAppService.MarkInTransitAsync(parcelId);

    [HttpPost]
    [Route("{parcelId}/mark-arrived")]
    public Task<ParcelShipmentDetailDto> MarkArrivedAsync(Guid parcelId, MarkParcelArrivedDto input)
        => _parcelAppService.MarkArrivedAsync(parcelId, input);

    [HttpPost]
    [Route("{parcelId}/deliver")]
    public Task<ParcelShipmentDetailDto> DeliverAsync(Guid parcelId, DeliverParcelDto input)
        => _parcelAppService.DeliverAsync(parcelId, input);

    [HttpPost]
    [Route("{parcelId}/report-exception")]
    public Task<ParcelShipmentDetailDto> ReportExceptionAsync(Guid parcelId, ReportParcelExceptionDto input)
        => _parcelAppService.ReportExceptionAsync(parcelId, input);

    [HttpPost]
    [Route("{parcelId}/cancel")]
    public Task<ParcelShipmentDetailDto> CancelAsync(Guid parcelId, CancelParcelDto input)
        => _parcelAppService.CancelAsync(parcelId, input);
}
