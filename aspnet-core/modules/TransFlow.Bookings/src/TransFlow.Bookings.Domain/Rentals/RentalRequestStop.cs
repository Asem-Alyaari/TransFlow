using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Bookings.Rentals;

public class RentalRequestStop : Entity<Guid>
{
    public Guid RentalRequestId { get; internal set; }
    public int StopOrder { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int DurationMinutes { get; private set; }

    private RentalRequestStop()
    {
    }

    public RentalRequestStop(
        Guid id,
        Guid rentalRequestId,
        int stopOrder,
        string name,
        int durationMinutes)
        : base(id)
    {
        RentalRequestId = rentalRequestId;
        StopOrder = stopOrder;
        Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: BookingsConsts.MaxPointNameLength).Trim();
        DurationMinutes = Math.Max(0, durationMinutes);
    }
}
