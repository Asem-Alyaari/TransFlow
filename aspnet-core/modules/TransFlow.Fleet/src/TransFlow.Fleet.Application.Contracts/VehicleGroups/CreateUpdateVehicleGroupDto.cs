using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.VehicleGroups;

public class CreateUpdateVehicleGroupDto
{
    [Required]
    public Guid VehicleTypeId { get; set; }

    [Required]
    [StringLength(VehicleGroupConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(VehicleGroupConsts.MaxForeignNameLength)]
    public string? ForeignName { get; set; }

    public bool IsActive { get; set; } = true;

    public bool SteeringOnLeft { get; set; } = true;

    [Range(VehicleGroupConsts.MinDecksCount, VehicleGroupConsts.MaxDecksCount)]
    public int DecksCount { get; set; } = 1;

    public bool AutoNumberSeats { get; set; } = true;

    public bool AlphanumericNumbering { get; set; } = true;

    [Required]
    public string SeatLayoutJson { get; set; } = string.Empty;

    public List<CreateUpdateVehicleGroupServiceDto> Services { get; set; } = new();
}
