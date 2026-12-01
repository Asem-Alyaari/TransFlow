using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace TransFlow.Fleet.Drivers;

/// <summary>
/// Represents a driver in the fleet module.
/// </summary>
public class Driver : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }

    public string Name { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string LicenseNumber { get; private set; } = string.Empty;

    public DriverStatus Status { get; private set; }

    private Driver()
    {
    }

    internal Driver(
        Guid id,
        string name,
        string phoneNumber,
        string licenseNumber,
        DriverStatus status = DriverStatus.Active,
        Guid? tenantId = null)
        : base(id)
    {
        SetName(name);
        SetPhoneNumber(phoneNumber);
        SetLicenseNumber(licenseNumber);
        Status = status;
        TenantId = tenantId;
    }

    internal void Update(
        string name,
        string phoneNumber,
        string licenseNumber,
        DriverStatus status)
    {
        SetName(name);
        SetPhoneNumber(phoneNumber);
        SetLicenseNumber(licenseNumber);
        Status = status;
    }

    public void SetStatus(DriverStatus status)
    {
        Status = status;
    }

    private void SetName(string name)
    {
        Name = Check.NotNullOrWhiteSpace(
            name,
            nameof(name),
            maxLength: DriverConsts.MaxNameLength).Trim();
    }

    private void SetPhoneNumber(string phoneNumber)
    {
        PhoneNumber = Check.NotNullOrWhiteSpace(
            phoneNumber,
            nameof(phoneNumber),
            maxLength: DriverConsts.MaxPhoneNumberLength).Trim();
    }

    private void SetLicenseNumber(string licenseNumber)
    {
        LicenseNumber = Check.NotNullOrWhiteSpace(
            licenseNumber,
            nameof(licenseNumber),
            maxLength: DriverConsts.MaxLicenseNumberLength).Trim();
    }
}
