using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleGroups;

public class GetVehicleGroupsInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public Guid? VehicleTypeId { get; set; }

    public bool? IsActive { get; set; }
}
