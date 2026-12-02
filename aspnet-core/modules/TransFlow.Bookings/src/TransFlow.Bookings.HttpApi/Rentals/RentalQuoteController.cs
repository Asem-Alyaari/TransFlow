using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TransFlow.Fleet.Integration;
using Volo.Abp;

namespace TransFlow.Bookings.Rentals;

[Area(BookingsRemoteServiceConsts.ModuleName)]
[RemoteService(Name = BookingsRemoteServiceConsts.RemoteServiceName)]
[Route("api/bookings/quotes")]
public class RentalQuoteController : BookingsController, IRentalQuoteAppService
{
    private readonly IRentalQuoteAppService _rentalQuoteAppService;

    public RentalQuoteController(IRentalQuoteAppService rentalQuoteAppService)
    {
        _rentalQuoteAppService = rentalQuoteAppService;
    }

    [HttpGet]
    [Route("requests")]
    public Task<List<RentalRequestDto>> GetRequestsAsync([FromQuery] RfqStatus? status = null)
        => _rentalQuoteAppService.GetRequestsAsync(status);

    [HttpGet]
    [Route("requests/{id}")]
    public Task<RentalRequestDto> GetRequestAsync(Guid id)
        => _rentalQuoteAppService.GetRequestAsync(id);

    [HttpPost]
    [Route("requests/{requestId}/quotes")]
    public Task<RentalQuoteDto> SubmitQuoteAsync(Guid requestId, SubmitRentalQuoteDto input)
        => _rentalQuoteAppService.SubmitQuoteAsync(requestId, input);

    [HttpGet]
    [Route("vehicles-lookup")]
    public Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync()
        => _rentalQuoteAppService.GetActiveVehiclesLookupAsync();
}
