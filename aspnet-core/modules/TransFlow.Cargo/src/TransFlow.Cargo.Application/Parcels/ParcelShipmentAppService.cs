using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Cargo.Permissions;
using TransFlow.Operations.Integration;
using TransFlow.Operations.Stations;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Cargo.Parcels;

[Authorize(CargoPermissions.Parcels.Default)]
public class ParcelShipmentAppService : CargoAppService, IParcelShipmentAppService
{
    private readonly IRepository<ParcelShipment, Guid> _parcelRepository;
    private readonly ParcelShipmentManager _parcelManager;
    private readonly IOperationsIntegrationService _operationsIntegrationService;

    public ParcelShipmentAppService(
        IRepository<ParcelShipment, Guid> parcelRepository,
        ParcelShipmentManager parcelManager,
        IOperationsIntegrationService operationsIntegrationService)
    {
        _parcelRepository = parcelRepository;
        _parcelManager = parcelManager;
        _operationsIntegrationService = operationsIntegrationService;
    }

    public async Task<List<StationLookupDto>> GetStationsLookupAsync()
    {
        return await _operationsIntegrationService.GetStationsLookupAsync();
    }

    public async Task<PagedResultDto<ParcelShipmentListDto>> GetListAsync(GetParcelsInputDto input)
    {
        var queryable = await _parcelRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.WaybillNumber.Contains(filter) ||
                x.SenderName.Contains(filter) ||
                x.SenderPhone.Contains(filter) ||
                x.ReceiverName.Contains(filter) ||
                x.ReceiverPhone.Contains(filter));
        }

        if (input.Status.HasValue)
        {
            queryable = queryable.Where(x => x.Status == input.Status.Value);
        }

        if (input.OriginStationId.HasValue)
        {
            queryable = queryable.Where(x => x.OriginStationId == input.OriginStationId.Value);
        }

        if (input.DestinationStationId.HasValue)
        {
            queryable = queryable.Where(x => x.DestinationStationId == input.DestinationStationId.Value);
        }

        if (input.PaymentTerm.HasValue)
        {
            queryable = queryable.Where(x => x.PaymentTerm == input.PaymentTerm.Value);
        }

        if (input.AssignedTripId.HasValue)
        {
            queryable = queryable.Where(x => x.AssignedTripId == input.AssignedTripId.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(ParcelShipment.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<ParcelShipmentListDto>(
            totalCount,
            items.Select(CargoDtoMapper.ToListDto).ToList());
    }

    public async Task<ParcelShipmentDetailDto> GetAsync(Guid id)
    {
        var query = await _parcelRepository.WithDetailsAsync(x => x.TrackingEvents);
        var parcel = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == id))
            ?? throw new BusinessException(CargoErrorCodes.ParcelNotFound);

        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Create)]
    public async Task<ParcelShipmentDetailDto> CreateAsync(CreateParcelShipmentDto input)
    {
        var parcel = await _parcelManager.CreateAsync(
            input.SenderName,
            input.SenderPhone,
            input.SenderIdNumber,
            input.ReceiverName,
            input.ReceiverPhone,
            input.ReceiverIdNumber,
            input.OriginStationId,
            input.DestinationStationId,
            input.Category,
            input.PieceCount,
            input.ActualWeightKg,
            input.LengthCm,
            input.WidthCm,
            input.HeightCm,
            input.DeclaredValue,
            input.ContentDescription,
            input.PaymentTerm,
            input.PaymentMethod);

        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.AssignTrip)]
    public async Task<List<AvailableTripForCargoDto>> GetAvailableTripsAsync(Guid parcelId)
    {
        var parcel = await _parcelRepository.FindAsync(parcelId)
            ?? throw new BusinessException(CargoErrorCodes.ParcelNotFound);

        return await _operationsIntegrationService.GetTripsAvailableForCargoAsync(
            parcel.OriginStationId,
            parcel.DestinationStationId,
            null);
    }

    [Authorize(CargoPermissions.Parcels.AssignTrip)]
    public async Task<ParcelShipmentDetailDto> AssignToTripAsync(Guid parcelId, AssignParcelToTripDto input)
    {
        var parcel = await _parcelManager.AssignToTripAsync(parcelId, input.TripId, input.Notes);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.AssignTrip)]
    public async Task<ParcelShipmentDetailDto> UnassignFromTripAsync(Guid parcelId)
    {
        var parcel = await _parcelManager.UnassignFromTripAsync(parcelId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Receive)]
    public async Task<ParcelShipmentDetailDto> MarkInTransitAsync(Guid parcelId)
    {
        var parcel = await _parcelManager.MarkInTransitAsync(parcelId);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Receive)]
    public async Task<ParcelShipmentDetailDto> MarkArrivedAsync(Guid parcelId, MarkParcelArrivedDto input)
    {
        var parcel = await _parcelManager.MarkArrivedAsync(parcelId, input?.Notes);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Deliver)]
    public async Task<ParcelShipmentDetailDto> DeliverAsync(Guid parcelId, DeliverParcelDto input)
    {
        var parcel = await _parcelManager.DeliverAsync(
            parcelId,
            input.ReceivedByName,
            input.ReceivedByIdNumber,
            input.DeliveryOtp,
            input.PaymentMethod,
            input.DeliveryNotes);

        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Receive)]
    public async Task<ParcelShipmentDetailDto> ReportExceptionAsync(Guid parcelId, ReportParcelExceptionDto input)
    {
        var parcel = await _parcelManager.ReportExceptionAsync(parcelId, input.TargetStatus, input.Notes);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }

    [Authorize(CargoPermissions.Parcels.Cancel)]
    public async Task<ParcelShipmentDetailDto> CancelAsync(Guid parcelId, CancelParcelDto input)
    {
        var parcel = await _parcelManager.CancelAsync(parcelId, input?.Reason);
        await CurrentUnitOfWork!.SaveChangesAsync();
        return CargoDtoMapper.ToDetailDto(parcel);
    }
}
