using System;
using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.Vehicles;

public class CreateUpdateVehicleDto
{
    [Required]
    [StringLength(VehicleConsts.MaxPlateNumberLength)]
    public string PlateNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(VehicleConsts.MaxTypeLength)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
    public decimal Capacity { get; set; }

    public VehicleStatus Status { get; set; } = VehicleStatus.Available;
}
