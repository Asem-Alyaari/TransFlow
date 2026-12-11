using System;
using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.VehicleGroups;

public class CreateUpdateVehicleGroupServiceDto
{
    [Required]
    public Guid VehicleServiceId { get; set; }

    [Range(typeof(decimal), "0", "99999999", ParseLimitsInInvariantCulture = true)]
    public decimal? AmountOrPercent { get; set; }

    public bool IsPercentage { get; set; }

    [StringLength(VehicleGroupConsts.MaxCurrencyLength)]
    public string? Currency { get; set; }

    [StringLength(VehicleGroupConsts.MaxNotesLength)]
    public string? Notes { get; set; }
}
