using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransFlow.Fleet.Integration;
using TransFlow.Fleet.Vehicles;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace TransFlow.Bookings.Rentals;

public class RentalQuoteManager : DomainService
{
    private readonly IRepository<RentalRequest, Guid> _rentalRequestRepository;
    private readonly IFleetIntegrationService _fleetIntegrationService;

    public RentalQuoteManager(
        IRepository<RentalRequest, Guid> rentalRequestRepository,
        IFleetIntegrationService fleetIntegrationService)
    {
        _rentalRequestRepository = rentalRequestRepository;
        _fleetIntegrationService = fleetIntegrationService;
    }

    public async Task<(RentalRequest Request, RentalQuote Quote)> SubmitQuoteAsync(
        Guid requestId,
        Guid vehicleId,
        decimal totalPrice,
        IEnumerable<string> includedServices,
        DateOnly? validUntil,
        string? notes)
    {
        var query = await _rentalRequestRepository.WithDetailsAsync(r => r.StopPoints, r => r.Quotes);
        var request = await AsyncExecuter.FirstOrDefaultAsync(query, r => r.Id == requestId);
        if (request == null)
        {
            throw new BusinessException(BookingsErrorCodes.RentalRequestNotFound);
        }

        if (request.Status != RfqStatus.Open && request.Status != RfqStatus.QuotesReceived)
        {
            throw new BusinessException(BookingsErrorCodes.RentalRequestClosedForQuotes)
                .WithData("Status", request.Status);
        }

        var vehicle = await _fleetIntegrationService.FindVehicleAsync(vehicleId);
        if (vehicle == null ||
            (vehicle.Status != VehicleStatus.Available && vehicle.Status != VehicleStatus.OnTrip))
        {
            throw new BusinessException(BookingsErrorCodes.InvalidVehicleForQuote);
        }

        var quote = request.AddQuote(
            GuidGenerator.Create(),
            vehicle.Id,
            vehicle.Type,
            vehicle.PlateNumber,
            totalPrice,
            includedServices,
            validUntil,
            notes);

        await _rentalRequestRepository.UpdateAsync(request, autoSave: true);
        return (request, quote);
    }
}
