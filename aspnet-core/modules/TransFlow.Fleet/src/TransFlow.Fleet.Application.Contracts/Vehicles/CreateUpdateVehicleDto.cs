using System;
using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.Vehicles;

public class CreateUpdateVehicleDto
{
    [Required]
    [StringLength(VehicleConsts.MaxVehicleNumberLength)]
    public string VehicleNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(VehicleConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(VehicleConsts.MaxForeignNameLength)]
    public string? ForeignName { get; set; }

    [Required]
    public Guid? VehicleGroupId { get; set; }

    [StringLength(VehicleConsts.MaxDescriptionLength)]
    public string? Description { get; set; }

    [StringLength(VehicleConsts.MaxForeignDescriptionLength)]
    public string? ForeignDescription { get; set; }

    [Required]
    [StringLength(VehicleConsts.MaxModelLength)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0", "9999999999", ParseLimitsInInvariantCulture = true)]
    public decimal Odometer { get; set; }

    [Required]
    [StringLength(VehicleConsts.MaxPlateNumberLength)]
    public string PlateNumber { get; set; } = string.Empty;

    [StringLength(VehicleConsts.MaxAdminNumberLength)]
    public string? AdminNumber { get; set; }

    [Required]
    [Range(VehicleConsts.MinManufactureYear, VehicleConsts.MaxManufactureYear)]
    public int ManufactureYear { get; set; } = DateTime.UtcNow.Year;

    [Required]
    public VehicleStatus Status { get; set; } = VehicleStatus.Available;

    [StringLength(VehicleConsts.MaxStatusDescriptionLength)]
    public string? StatusDescription { get; set; }

    [StringLength(VehicleConsts.MaxForeignStatusDescriptionLength)]
    public string? ForeignStatusDescription { get; set; }

    [StringLength(VehicleConsts.MaxCostCenterLength)]
    public string? CostCenter { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
    public decimal? MaxCargoWeightKg { get; set; }

    public DateTime? LicenseExpiry { get; set; }

    public Guid? PrimaryDefaultDriverId { get; set; }

    public Guid? SecondaryDefaultDriverId { get; set; }
}
