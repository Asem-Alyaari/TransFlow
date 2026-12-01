using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.Drivers;

public class UpdateDriverStatusDto
{
    [Required]
    public DriverStatus Status { get; set; }
}
