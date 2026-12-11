using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo.Baggage;

public interface IPassengerBaggageAppService : IApplicationService
{
    Task<BaggagePnrLookupResultDto> LookupByPnrAsync(string pnr);
    Task<BaggageExcessCalculationDto> CalculateExcessAsync(CalculateBaggageExcessInputDto input);
    Task<PassengerBaggageDto> CheckInAsync(CheckInBaggageDto input);
    Task<PagedResultDto<PassengerBaggageDto>> GetListAsync(GetBaggageListInputDto input);
    Task<PassengerBaggageDto> UpdateStatusAsync(Guid id, UpdateBaggageStatusDto input);
}
