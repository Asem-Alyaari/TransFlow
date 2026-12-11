using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleServices;

public class GetVehicleServicesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public bool? IsActive { get; set; }
}
