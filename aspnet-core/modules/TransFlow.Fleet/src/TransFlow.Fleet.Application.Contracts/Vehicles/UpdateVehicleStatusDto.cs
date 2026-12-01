using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.Vehicles;

public class UpdateVehicleStatusDto
{
    [Required]
    public VehicleStatus Status { get; set; }
}
