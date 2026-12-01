using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Drivers;

public class GetDriversInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }

    public DriverStatus? Status { get; set; }
}
