using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Stations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TransFlow.Cargo.Parcels;

public interface IParcelShipmentAppService : IApplicationService
{
    Task<List<StationLookupDto>> GetStationsLookupAsync();
    Task<PagedResultDto<ParcelShipmentListDto>> GetListAsync(GetParcelsInputDto input);
    Task<ParcelShipmentDetailDto> GetAsync(Guid id);
    Task<ParcelShipmentDetailDto> CreateAsync(CreateParcelShipmentDto input);
    Task<List<AvailableTripForCargoDto>> GetAvailableTripsAsync(Guid parcelId);
    Task<ParcelShipmentDetailDto> AssignToTripAsync(Guid parcelId, AssignParcelToTripDto input);
    Task<ParcelShipmentDetailDto> UnassignFromTripAsync(Guid parcelId);
    Task<ParcelShipmentDetailDto> MarkInTransitAsync(Guid parcelId);
    Task<ParcelShipmentDetailDto> MarkArrivedAsync(Guid parcelId, MarkParcelArrivedDto input);
    Task<ParcelShipmentDetailDto> DeliverAsync(Guid parcelId, DeliverParcelDto input);
    Task<ParcelShipmentDetailDto> ReportExceptionAsync(Guid parcelId, ReportParcelExceptionDto input);
    Task<ParcelShipmentDetailDto> CancelAsync(Guid parcelId, CancelParcelDto input);
}
