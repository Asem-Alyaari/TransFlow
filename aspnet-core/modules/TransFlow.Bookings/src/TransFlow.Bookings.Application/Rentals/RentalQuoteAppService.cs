using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Bookings.Permissions;
using TransFlow.Fleet.Integration;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Bookings.Rentals;

[Authorize(BookingsPermissions.Quotes.Default)]
public class RentalQuoteAppService : BookingsAppService, IRentalQuoteAppService
{
    private readonly IRepository<RentalRequest, Guid> _rentalRequestRepository;
    private readonly RentalQuoteManager _rentalQuoteManager;
    private readonly IFleetIntegrationService _fleetIntegrationService;

    public RentalQuoteAppService(
        IRepository<RentalRequest, Guid> rentalRequestRepository,
        RentalQuoteManager rentalQuoteManager,
        IFleetIntegrationService fleetIntegrationService)
    {
        _rentalRequestRepository = rentalRequestRepository;
        _rentalQuoteManager = rentalQuoteManager;
        _fleetIntegrationService = fleetIntegrationService;
    }

    public async Task<List<RentalRequestDto>> GetRequestsAsync(RfqStatus? status = null)
    {
        var query = await _rentalRequestRepository.WithDetailsAsync(r => r.StopPoints, r => r.Quotes);
        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(r => r.Status).ThenBy(r => r.StartDate));

        return items.Select(MapToDto).ToList();
    }

    public async Task<RentalRequestDto> GetRequestAsync(Guid id)
    {
        var query = await _rentalRequestRepository.WithDetailsAsync(r => r.StopPoints, r => r.Quotes);
        var request = await AsyncExecuter.FirstOrDefaultAsync(query.Where(r => r.Id == id));
        if (request == null)
        {
            throw new BusinessException(BookingsErrorCodes.RentalRequestNotFound);
        }

        return MapToDto(request);
    }

    [Authorize(BookingsPermissions.Quotes.SubmitQuote)]
    public async Task<RentalQuoteDto> SubmitQuoteAsync(Guid requestId, SubmitRentalQuoteDto input)
    {
        DateOnly? validUntil = null;
        if (!string.IsNullOrWhiteSpace(input.ValidUntil))
        {
            if (!DateOnly.TryParseExact(input.ValidUntil.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                throw new UserFriendlyException($"صيغة تاريخ الصلاحية غير صحيحة: {input.ValidUntil}");
            }
            validUntil = parsed;
        }

        var (_, quote) = await _rentalQuoteManager.SubmitQuoteAsync(
            requestId,
            input.VehicleId,
            input.TotalPrice,
            input.IncludedServices,
            validUntil,
            input.Notes);

        return MapQuoteToDto(quote);
    }

    public Task<List<FleetVehicleLookupDto>> GetActiveVehiclesLookupAsync()
    {
        return _fleetIntegrationService.GetActiveVehiclesAsync();
    }

    private static RentalRequestDto MapToDto(RentalRequest r) => new()
    {
        Id = r.Id,
        RequestCode = r.RequestCode,
        CustomerName = r.CustomerName,
        CustomerPhone = r.CustomerPhone,
        Status = r.Status,
        Purpose = r.Purpose,
        BusType = r.BusType,
        PassengerCount = r.PassengerCount,
        StartDate = r.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DurationDays = r.DurationDays,
        StartTime = r.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
        BudgetMin = r.BudgetMin,
        BudgetMax = r.BudgetMax,
        StartPointName = r.StartPointName,
        EndPointName = r.EndPointName,
        StopPoints = r.StopPoints
            .OrderBy(s => s.StopOrder)
            .Select(s => new RentalRequestStopDto
            {
                Id = s.Id,
                StopOrder = s.StopOrder,
                Name = s.Name,
                DurationMinutes = s.DurationMinutes,
            })
            .ToList(),
        Quotes = r.Quotes
            .OrderByDescending(q => q.CreationTime)
            .Select(MapQuoteToDto)
            .ToList(),
        CreationTime = r.CreationTime,
        CreatorId = r.CreatorId,
        LastModificationTime = r.LastModificationTime,
        LastModifierId = r.LastModifierId,
        IsDeleted = r.IsDeleted,
        DeleterId = r.DeleterId,
        DeletionTime = r.DeletionTime,
    };

    private static RentalQuoteDto MapQuoteToDto(RentalQuote q) => new()
    {
        Id = q.Id,
        RentalRequestId = q.RentalRequestId,
        VehicleId = q.VehicleId,
        VehicleModelSnapshot = q.VehicleModelSnapshot,
        VehiclePlateSnapshot = q.VehiclePlateSnapshot,
        TotalPrice = q.TotalPrice,
        IncludedServices = string.IsNullOrWhiteSpace(q.IncludedServicesCsv)
            ? new List<string>()
            : q.IncludedServicesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
        ValidUntil = q.ValidUntil?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        Notes = q.Notes,
        Status = q.Status,
        CreationTime = q.CreationTime,
        CreatorId = q.CreatorId,
        LastModificationTime = q.LastModificationTime,
        LastModifierId = q.LastModifierId,
        IsDeleted = q.IsDeleted,
        DeleterId = q.DeleterId,
        DeletionTime = q.DeletionTime,
    };
}
