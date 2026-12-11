using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace TransFlow.Fleet.VehicleGroups;

/// <summary>
/// Associates an onboard service with a <see cref="VehicleGroup"/> and optional pricing/notes.
/// </summary>
public class VehicleGroupService : Entity<Guid>
{
    public Guid VehicleGroupId { get; private set; }

    public Guid VehicleServiceId { get; private set; }

    public decimal? AmountOrPercent { get; private set; }

    public bool IsPercentage { get; private set; }

    public string? Currency { get; private set; }

    public string? Notes { get; private set; }

    private VehicleGroupService()
    {
    }

    internal VehicleGroupService(
        Guid id,
        Guid vehicleGroupId,
        Guid vehicleServiceId,
        decimal? amountOrPercent = null,
        bool isPercentage = false,
        string? currency = null,
        string? notes = null)
        : base(id)
    {
        VehicleGroupId = vehicleGroupId;
        VehicleServiceId = vehicleServiceId;
        AmountOrPercent = amountOrPercent.HasValue
            ? decimal.Round(amountOrPercent.Value, 2, MidpointRounding.AwayFromZero)
            : null;
        IsPercentage = isPercentage;
        Currency = string.IsNullOrWhiteSpace(currency)
            ? null
            : Check.Length(currency.Trim(), nameof(currency), maxLength: VehicleGroupConsts.MaxCurrencyLength);
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null
            : Check.Length(notes.Trim(), nameof(notes), maxLength: VehicleGroupConsts.MaxNotesLength);
    }
}
