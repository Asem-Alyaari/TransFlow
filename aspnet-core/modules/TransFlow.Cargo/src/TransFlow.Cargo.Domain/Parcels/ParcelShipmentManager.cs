using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using TransFlow.Cargo.Tariffs;
using TransFlow.Operations.Integration;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Timing;

namespace TransFlow.Cargo.Parcels;

public class ParcelShipmentManager : DomainService
{
    private readonly IRepository<ParcelShipment, Guid> _parcelRepository;
    private readonly IRepository<ParcelTariff, Guid> _tariffRepository;
    private readonly CargoTariffCalculator _tariffCalculator;
    private readonly IOperationsIntegrationService _operationsIntegrationService;
    private readonly IClock _clock;

    public ParcelShipmentManager(
        IRepository<ParcelShipment, Guid> parcelRepository,
        IRepository<ParcelTariff, Guid> tariffRepository,
        CargoTariffCalculator tariffCalculator,
        IOperationsIntegrationService operationsIntegrationService,
        IClock clock)
    {
        _parcelRepository = parcelRepository;
        _tariffRepository = tariffRepository;
        _tariffCalculator = tariffCalculator;
        _operationsIntegrationService = operationsIntegrationService;
        _clock = clock;
    }

    public async Task<ParcelShipment> CreateAsync(
        string senderName,
        string senderPhone,
        string senderIdNumber,
        string receiverName,
        string receiverPhone,
        string? receiverIdNumber,
        Guid originStationId,
        Guid destinationStationId,
        ParcelCategory category,
        int pieceCount,
        decimal actualWeightKg,
        decimal? lengthCm,
        decimal? widthCm,
        decimal? heightCm,
        decimal declaredValue,
        string contentDescription,
        ParcelPaymentTerm paymentTerm,
        CargoPaymentMethod? paymentMethod)
    {
        if (originStationId == destinationStationId)
        {
            throw new BusinessException(CargoErrorCodes.OriginAndDestinationCannotBeSame);
        }

        var stations = await _operationsIntegrationService.GetStationsLookupAsync();
        var originStation = stations.FirstOrDefault(s => s.Id == originStationId)
            ?? throw new BusinessException(CargoErrorCodes.StationNotFound);
        var destinationStation = stations.FirstOrDefault(s => s.Id == destinationStationId)
            ?? throw new BusinessException(CargoErrorCodes.StationNotFound);

        var tariff = await AsyncExecuter.FirstOrDefaultAsync(
            (await _tariffRepository.GetQueryableAsync()).Where(t => t.Category == category))
            ?? throw new BusinessException(CargoErrorCodes.ParcelTariffNotFound);

        var calc = _tariffCalculator.CalculateParcelPrice(
            tariff,
            actualWeightKg,
            lengthCm,
            widthCm,
            heightCm,
            declaredValue);

        var waybillNumber = await GenerateUniqueWaybillNumberAsync();
        var deliveryOtp = GenerateDeliveryOtp();
        var now = _clock.Now;

        var parcel = new ParcelShipment(
            GuidGenerator.Create(),
            GuidGenerator.Create(),
            waybillNumber,
            senderName,
            senderPhone,
            senderIdNumber,
            receiverName,
            receiverPhone,
            receiverIdNumber,
            originStation.Id,
            originStation.Name,
            destinationStation.Id,
            destinationStation.Name,
            category,
            pieceCount,
            calc.ActualWeightKg,
            lengthCm,
            widthCm,
            heightCm,
            calc.VolumetricWeightKg,
            calc.ChargeableWeightKg,
            declaredValue,
            contentDescription,
            calc.ShippingFee,
            calc.FragileFee,
            calc.InsuranceFee,
            calc.TotalFee,
            paymentTerm,
            paymentMethod,
            now,
            deliveryOtp);

        return await _parcelRepository.InsertAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> AssignToTripAsync(Guid parcelId, Guid tripId, string? notes = null)
    {
        var parcel = await GetWithDetailsAsync(parcelId);

        if (parcel.Status != ParcelStatus.ReceivedAtOrigin)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", parcel.Status)
                .WithData("TargetStatus", ParcelStatus.AssignedToTrip);
        }

        var eligibleTrips = await _operationsIntegrationService.GetTripsAvailableForCargoAsync(
            parcel.OriginStationId,
            parcel.DestinationStationId,
            null);

        var targetTrip = eligibleTrips.FirstOrDefault(t => t.TripId == tripId)
            ?? throw new BusinessException(CargoErrorCodes.TripNotAvailableForParcel);

        await _operationsIntegrationService.ReserveCargoWeightAsync(tripId, parcel.ActualWeightKg);

        parcel.AssignToTrip(
            GuidGenerator.Create(),
            targetTrip.TripId,
            targetTrip.TripCode,
            targetTrip.TripDate,
            _clock.Now,
            notes);

        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> UnassignFromTripAsync(Guid parcelId, string? notes = null)
    {
        var parcel = await GetWithDetailsAsync(parcelId);

        if (parcel.Status != ParcelStatus.AssignedToTrip || !parcel.AssignedTripId.HasValue)
        {
            throw new BusinessException(CargoErrorCodes.InvalidParcelStatusTransition)
                .WithData("CurrentStatus", parcel.Status)
                .WithData("TargetStatus", ParcelStatus.ReceivedAtOrigin);
        }

        var oldTripId = parcel.AssignedTripId.Value;
        await _operationsIntegrationService.ReleaseCargoWeightAsync(oldTripId, parcel.ActualWeightKg);

        parcel.UnassignFromTrip(GuidGenerator.Create(), notes);
        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> MarkInTransitAsync(Guid parcelId, string? notes = null)
    {
        var parcel = await GetWithDetailsAsync(parcelId);
        parcel.MarkInTransit(GuidGenerator.Create(), notes);
        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> MarkArrivedAsync(Guid parcelId, string? notes = null)
    {
        var parcel = await GetWithDetailsAsync(parcelId);
        parcel.MarkArrived(GuidGenerator.Create(), _clock.Now, notes);
        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> DeliverAsync(
        Guid parcelId,
        string receivedByName,
        string receivedByIdNumber,
        string? deliveryOtp,
        CargoPaymentMethod? paymentMethod,
        string? deliveryNotes)
    {
        var parcel = await GetWithDetailsAsync(parcelId);
        parcel.Deliver(
            GuidGenerator.Create(),
            receivedByName,
            receivedByIdNumber,
            deliveryOtp,
            paymentMethod,
            deliveryNotes,
            _clock.Now);

        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> ReportExceptionAsync(
        Guid parcelId,
        ParcelStatus targetStatus,
        string notes)
    {
        var parcel = await GetWithDetailsAsync(parcelId);
        parcel.ReportException(GuidGenerator.Create(), targetStatus, notes);
        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    public async Task<ParcelShipment> CancelAsync(Guid parcelId, string? reason = null)
    {
        var parcel = await GetWithDetailsAsync(parcelId);
        parcel.Cancel(GuidGenerator.Create(), reason);
        return await _parcelRepository.UpdateAsync(parcel, autoSave: true);
    }

    private async Task<ParcelShipment> GetWithDetailsAsync(Guid parcelId)
    {
        var query = await _parcelRepository.WithDetailsAsync(x => x.TrackingEvents);
        var parcel = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.Id == parcelId));
        return parcel ?? throw new BusinessException(CargoErrorCodes.ParcelNotFound);
    }

    public async Task<string> GenerateUniqueWaybillNumberAsync()
    {
        var year = _clock.Now.Year;
        var prefix = $"PKG-{year}-";
        var existingCount = await _parcelRepository.CountAsync(p => p.WaybillNumber.StartsWith(prefix));
        var sequence = 1001 + existingCount;

        for (var attempt = 0; attempt < 100; attempt++)
        {
            var candidate = $"{prefix}{(sequence + attempt):D4}";
            var exists = await _parcelRepository.AnyAsync(p => p.WaybillNumber == candidate);
            if (!exists)
            {
                return candidate;
            }
        }

        return $"{prefix}{RandomNumberGenerator.GetInt32(1000, 9999)}";
    }

    public static string GenerateDeliveryOtp()
    {
        return RandomNumberGenerator.GetInt32(100000, 1000000).ToString(CultureInfo.InvariantCulture);
    }
}
