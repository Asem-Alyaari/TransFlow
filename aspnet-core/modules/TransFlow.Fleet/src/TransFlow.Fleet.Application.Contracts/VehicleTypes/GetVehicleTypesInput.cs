using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.VehicleTypes;

public class GetVehicleTypesInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public bool? IsActive { get; set; }
}
