using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TransFlow.Bookings.Rentals;

public class RentalRequest : FullAuditedAggregateRoot<Guid>
{
    public string RequestCode { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string? CustomerPhone { get; private set; }
    public RfqStatus Status { get; private set; } = RfqStatus.Open;
    public RfqPurpose Purpose { get; private set; }
    public RentalBusType BusType { get; private set; }
    public int PassengerCount { get; private set; }
    public DateOnly StartDate { get; private set; }
    public int DurationDays { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public decimal BudgetMin { get; private set; }
    public decimal BudgetMax { get; private set; }
    public string StartPointName { get; private set; } = string.Empty;
    public string EndPointName { get; private set; } = string.Empty;

    public virtual ICollection<RentalRequestStop> StopPoints { get; private set; }
    public virtual ICollection<RentalQuote> Quotes { get; private set; }

    private RentalRequest()
    {
        StopPoints = new Collection<RentalRequestStop>();
        Quotes = new Collection<RentalQuote>();
    }

    public RentalRequest(
        Guid id,
        string requestCode,
        string customerName,
        string? customerPhone,
        RfqPurpose purpose,
        RentalBusType busType,
        int passengerCount,
        DateOnly startDate,
        int durationDays,
        TimeOnly startTime,
        decimal budgetMin,
        decimal budgetMax,
        string startPointName,
        string endPointName,
        RfqStatus status = RfqStatus.Open)
        : base(id)
    {
        StopPoints = new Collection<RentalRequestStop>();
        Quotes = new Collection<RentalQuote>();

        RequestCode = Check.NotNullOrWhiteSpace(requestCode, nameof(requestCode), maxLength: BookingsConsts.MaxRequestCodeLength).Trim().ToUpperInvariant();
        CustomerName = Check.NotNullOrWhiteSpace(customerName, nameof(customerName), maxLength: BookingsConsts.MaxPassengerNameLength).Trim();
        CustomerPhone = string.IsNullOrWhiteSpace(customerPhone) ? null : customerPhone.Trim();
        Purpose = purpose;
        BusType = busType;
        PassengerCount = Math.Max(1, passengerCount);
        StartDate = startDate;
        DurationDays = Math.Max(1, durationDays);
        StartTime = startTime;
        BudgetMin = Math.Max(0m, Math.Round(budgetMin, 2, MidpointRounding.AwayFromZero));
        BudgetMax = Math.Max(BudgetMin, Math.Round(budgetMax, 2, MidpointRounding.AwayFromZero));
        StartPointName = Check.NotNullOrWhiteSpace(startPointName, nameof(startPointName), maxLength: BookingsConsts.MaxPointNameLength).Trim();
        EndPointName = Check.NotNullOrWhiteSpace(endPointName, nameof(endPointName), maxLength: BookingsConsts.MaxPointNameLength).Trim();
        Status = status;
    }

    public void AddStopPoint(Guid id, int stopOrder, string name, int durationMinutes)
    {
        StopPoints.Add(new RentalRequestStop(id, Id, stopOrder, name, durationMinutes));
    }

    public RentalQuote AddQuote(
        Guid quoteId,
        Guid vehicleId,
        string vehicleModelSnapshot,
        string vehiclePlateSnapshot,
        decimal totalPrice,
        IEnumerable<string> includedServices,
        DateOnly? validUntil,
        string? notes,
        QuoteStatus initialStatus = QuoteStatus.Submitted)
    {
        if (Status != RfqStatus.Open && Status != RfqStatus.QuotesReceived)
        {
            throw new BusinessException(BookingsErrorCodes.RentalRequestClosedForQuotes)
                .WithData("Status", Status);
        }

        if (totalPrice < 0m)
        {
            throw new BusinessException(BookingsErrorCodes.InvalidQuotePrice);
        }

        var csv = string.Join(",", (includedServices ?? Enumerable.Empty<string>())
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct());

        var quote = new RentalQuote(
            quoteId,
            Id,
            vehicleId,
            vehicleModelSnapshot,
            vehiclePlateSnapshot,
            totalPrice,
            csv,
            validUntil,
            notes,
            initialStatus);

        Quotes.Add(quote);

        if (Status == RfqStatus.Open)
        {
            Status = RfqStatus.QuotesReceived;
        }

        return quote;
    }

    public void MarkAwarded(Guid acceptedQuoteId)
    {
        foreach (var quote in Quotes)
        {
            quote.SetStatus(quote.Id == acceptedQuoteId ? QuoteStatus.Accepted : QuoteStatus.Rejected);
        }
        Status = RfqStatus.Awarded;
    }

    public void MarkExpired()
    {
        Status = RfqStatus.Expired;
    }
}
