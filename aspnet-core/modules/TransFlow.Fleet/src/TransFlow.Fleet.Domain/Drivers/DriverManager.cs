using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace TransFlow.Fleet.Drivers;

/// <summary>
/// Domain service enforcing business invariants for <see cref="Driver"/> entities.
/// </summary>
public class DriverManager : DomainService
{
    private readonly IDriverRepository _driverRepository;

    public DriverManager(IDriverRepository driverRepository)
    {
        _driverRepository = driverRepository;
    }

    public async Task<Driver> CreateAsync(
        string name,
        string phoneNumber,
        string licenseNumber,
        DriverStatus status = DriverStatus.Active,
        CancellationToken cancellationToken = default)
    {
        var normalizedLicense = Check.NotNullOrWhiteSpace(
            licenseNumber,
            nameof(licenseNumber),
            maxLength: DriverConsts.MaxLicenseNumberLength).Trim();

        await EnsureLicenseNumberIsUniqueAsync(normalizedLicense, excludedId: null, cancellationToken);

        return new Driver(
            GuidGenerator.Create(),
            name,
            phoneNumber,
            normalizedLicense,
            status,
            CurrentTenant.Id);
    }

    public async Task UpdateAsync(
        Driver driver,
        string name,
        string phoneNumber,
        string licenseNumber,
        DriverStatus status,
        CancellationToken cancellationToken = default)
    {
        Check.NotNull(driver, nameof(driver));

        var normalizedLicense = Check.NotNullOrWhiteSpace(
            licenseNumber,
            nameof(licenseNumber),
            maxLength: DriverConsts.MaxLicenseNumberLength).Trim();

        await EnsureLicenseNumberIsUniqueAsync(normalizedLicense, driver.Id, cancellationToken);

        driver.Update(name, phoneNumber, normalizedLicense, status);
    }

    private async Task EnsureLicenseNumberIsUniqueAsync(
        string licenseNumber,
        Guid? excludedId,
        CancellationToken cancellationToken)
    {
        var existing = await _driverRepository.FindByLicenseNumberAsync(licenseNumber, cancellationToken);
        if (existing is not null && existing.Id != excludedId)
        {
            throw new BusinessException(FleetErrorCodes.DuplicateLicenseNumber)
                .WithData("LicenseNumber", licenseNumber);
        }
    }
}
