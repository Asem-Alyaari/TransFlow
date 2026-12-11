using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.VehicleServices;

public class CreateUpdateVehicleServiceDto
{
    [Required]
    [StringLength(VehicleServiceConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(VehicleServiceConsts.MaxForeignNameLength)]
    public string? ForeignName { get; set; }

    [StringLength(VehicleServiceConsts.MaxIconLength)]
    public string? Icon { get; set; }

    [StringLength(VehicleServiceConsts.MaxDescriptionLength)]
    public string? Description { get; set; }

    [StringLength(VehicleServiceConsts.MaxForeignDescriptionLength)]
    public string? ForeignDescription { get; set; }

    public bool IsActive { get; set; } = true;
}
