using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Cargo.Baggage;

[Area(CargoRemoteServiceConsts.ModuleName)]
[RemoteService(Name = CargoRemoteServiceConsts.RemoteServiceName)]
[Route("api/cargo/baggage")]
public class PassengerBaggageController : CargoController, IPassengerBaggageAppService
{
    private readonly IPassengerBaggageAppService _baggageAppService;

    public PassengerBaggageController(IPassengerBaggageAppService baggageAppService)
    {
        _baggageAppService = baggageAppService;
    }

    [HttpGet]
    [Route("lookup-pnr/{pnr}")]
    public Task<BaggagePnrLookupResultDto> LookupByPnrAsync(string pnr)
        => _baggageAppService.LookupByPnrAsync(pnr);

    [HttpPost]
    [Route("calculate-excess")]
    public Task<BaggageExcessCalculationDto> CalculateExcessAsync(CalculateBaggageExcessInputDto input)
        => _baggageAppService.CalculateExcessAsync(input);

    [HttpPost]
    [Route("check-in")]
    public Task<PassengerBaggageDto> CheckInAsync(CheckInBaggageDto input)
        => _baggageAppService.CheckInAsync(input);

    [HttpGet]
    public Task<PagedResultDto<PassengerBaggageDto>> GetListAsync([FromQuery] GetBaggageListInputDto input)
        => _baggageAppService.GetListAsync(input);

    [HttpPost]
    [Route("{id}/status")]
    public Task<PassengerBaggageDto> UpdateStatusAsync(Guid id, UpdateBaggageStatusDto input)
        => _baggageAppService.UpdateStatusAsync(id, input);
}
