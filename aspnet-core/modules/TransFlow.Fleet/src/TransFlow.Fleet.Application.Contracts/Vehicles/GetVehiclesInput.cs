using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Vehicles;

public class GetVehiclesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public VehicleStatus? Status { get; set; }

    public string? Type { get; set; }

    public Guid? VehicleGroupId { get; set; }
}
