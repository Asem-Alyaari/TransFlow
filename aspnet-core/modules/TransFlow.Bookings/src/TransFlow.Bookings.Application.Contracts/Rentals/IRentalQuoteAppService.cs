using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Fleet.Integration;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings.Rentals;

public interface IRentalQuoteAppService : IApplicationService
{
    Task<List<RentalRequestDto>> GetRequestsAsync(RfqStatus? status = null);

    Task<RentalRequestDto> GetRequestAsync(Guid id);

    Task<RentalQuoteDto> SubmitQuoteAsync(Guid requestId, SubmitRentalQuoteDto input);

    Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync();
}
