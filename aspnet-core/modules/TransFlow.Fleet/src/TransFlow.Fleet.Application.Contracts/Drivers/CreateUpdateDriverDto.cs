using System.ComponentModel.DataAnnotations;

namespace TransFlow.Fleet.Drivers;

public class CreateUpdateDriverDto
{
    [Required]
    [StringLength(DriverConsts.MaxNameLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(DriverConsts.MaxPhoneNumberLength)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(DriverConsts.MaxLicenseNumberLength)]
    public string LicenseNumber { get; set; } = string.Empty;

    public DriverStatus Status { get; set; } = DriverStatus.Active;
}
