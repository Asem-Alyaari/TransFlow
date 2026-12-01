using System;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Drivers;

public class DriverDto : FullAuditedEntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;

    public DriverStatus Status { get; set; }
}
