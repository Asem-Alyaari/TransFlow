using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.VehicleTypes;

public class CreateUpdateVehicleTypeDto
{
    [Required]
    [StringLength(VehicleTypeConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(VehicleTypeConsts.MaxForeignNameLength)]
    public string? ForeignName { get; set; }

    [StringLength(VehicleTypeConsts.MaxDescriptionLength)]
    public string? Description { get; set; }

    [StringLength(VehicleTypeConsts.MaxForeignDescriptionLength)]
    public string? ForeignDescription { get; set; }

    public bool IsActive { get; set; } = true;
}
