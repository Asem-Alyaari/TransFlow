using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Bookings.Bookings;
using TransFlow.Operations.Stations;
using Volo.Abp.Application.Services;

namespace TransFlow.Bookings.Pos;

public interface IPosAppService : IApplicationService
{
    Task<List<StationLookupDto>> GetStationsLookupAsync();

    Task<List<PosTripSearchResultDto>> SearchTripsAsync(PosTripSearchInputDto input);

    Task<PosSeatMapDto> GetSeatMapAsync(Guid tripId, Guid fromStationId, Guid toStationId);

    Task<PosPricePreviewDto> PreviewPriceAsync(PosPricePreviewInputDto input);

    Task<BookingDetailDto> IssueTicketAsync(IssuePosTicketDto input);
}
