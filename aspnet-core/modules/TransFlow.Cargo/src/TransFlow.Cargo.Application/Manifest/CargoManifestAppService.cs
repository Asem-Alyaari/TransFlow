using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Cargo.Baggage;
using TransFlow.Cargo.Parcels;
using TransFlow.Cargo.Permissions;
using TransFlow.Operations.Integration;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Cargo.Manifest;

[Authorize(CargoPermissions.Manifest.Default)]
public class CargoManifestAppService : CargoAppService, ICargoManifestAppService
{
    private readonly IRepository<ParcelShipment, Guid> _parcelRepository;
    private readonly IRepository<PassengerBaggage, Guid> _baggageRepository;
    private readonly IOperationsIntegrationService _operationsIntegrationService;

    public CargoManifestAppService(
        IRepository<ParcelShipment, Guid> parcelRepository,
        IRepository<PassengerBaggage, Guid> baggageRepository,
        IOperationsIntegrationService operationsIntegrationService)
    {
        _parcelRepository = parcelRepository;
        _baggageRepository = baggageRepository;
        _operationsIntegrationService = operationsIntegrationService;
    }

    public async Task<List<OperationsTripLookupDto>> GetTripsLookupAsync(string? filter = null)
    {
        return await _operationsIntegrationService.GetTripsLookupAsync(filter);
    }

    public async Task<TripCargoManifestDto> GetTripManifestAsync(Guid tripId)
    {
        var trip = await _operationsIntegrationService.GetTripCargoCapacityAsync(tripId);

        var parcels = await AsyncExecuter.ToListAsync(
            (await _parcelRepository.GetQueryableAsync())
                .Where(p => p.AssignedTripId == tripId && p.Status != ParcelStatus.Cancelled)
                .OrderBy(p => p.WaybillNumber));

        var baggages = await AsyncExecuter.ToListAsync(
            (await _baggageRepository.GetQueryableAsync())
                .Where(b => b.TripId == tripId && b.Status != BaggageStatus.Cancelled)
                .OrderBy(b => b.BagTagNumber));

        var utilizationPercent = trip.MaxCargoWeightKg > 0m
            ? Math.Round(trip.BookedCargoWeightKg / trip.MaxCargoWeightKg * 100m, 1, MidpointRounding.AwayFromZero)
            : 0m;

        return new TripCargoManifestDto
        {
            TripId = trip.TripId,
            TripCode = trip.TripCode,
            RouteName = trip.RouteName,
            TripDate = trip.TripDate,
            DepartureTime = trip.DepartureTime,
            Status = trip.Status,
            VehiclePlateSnapshot = trip.VehiclePlateSnapshot,
            DriverNameSnapshot = trip.DriverNameSnapshot,
            MaxCargoWeightKg = trip.MaxCargoWeightKg,
            BookedCargoWeightKg = trip.BookedCargoWeightKg,
            RemainingCargoWeightKg = trip.RemainingCargoWeightKg,
            UtilizationPercent = utilizationPercent,
            TotalPrepaidAmount = parcels
                .Where(p => p.PaymentTerm == ParcelPaymentTerm.Prepaid)
                .Sum(p => p.TotalFee),
            TotalCollectAtDestinationAmount = parcels
                .Where(p => p.PaymentTerm == ParcelPaymentTerm.CollectAtDestination)
                .Sum(p => p.TotalFee),
            TotalBaggageFees = baggages.Sum(b => b.ExcessFee),
            TotalPiecesCount = parcels.Sum(p => p.PieceCount) + baggages.Sum(b => b.PieceCount),
            Parcels = parcels.Select(CargoDtoMapper.ToListDto).ToList(),
            Baggages = baggages.Select(CargoDtoMapper.ToDto).ToList(),
        };
    }
}
