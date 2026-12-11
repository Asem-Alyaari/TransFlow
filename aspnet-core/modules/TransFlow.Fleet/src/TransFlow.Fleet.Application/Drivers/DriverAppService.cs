using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TransFlow.Fleet.Permissions;
using Volo.Abp.Application.Dtos;

namespace TransFlow.Fleet.Drivers;

/// <summary>
/// Application service for managing <see cref="Driver"/> records.
/// </summary>
[Authorize]
public class DriverAppService : FleetAppService, IDriverAppService
{
    private readonly IDriverRepository _driverRepository;
    private readonly DriverManager _driverManager;

    public DriverAppService(
        IDriverRepository driverRepository,
        DriverManager driverManager)
    {
        _driverRepository = driverRepository;
        _driverManager = driverManager;
    }

    [Authorize(FleetPermissions.Drivers.Default)]
    public async Task<DriverDto> GetAsync(Guid id)
    {
        var driver = await _driverRepository.GetAsync(id);
        return ObjectMapper.Map<Driver, DriverDto>(driver);
    }

    [Authorize(FleetPermissions.Drivers.Default)]
    public async Task<PagedResultDto<DriverDto>> GetListAsync(GetDriversInput input)
    {
        var queryable = await _driverRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            var filter = input.Filter.Trim();
            queryable = queryable.Where(x =>
                x.Name.Contains(filter) ||
                x.PhoneNumber.Contains(filter) ||
                x.LicenseNumber.Contains(filter));
        }

        if (input.Status.HasValue)
        {
            queryable = queryable.Where(x => x.Status == input.Status.Value);
        }

        var totalCount = await AsyncExecuter.CountAsync(queryable);

        var sorting = string.IsNullOrWhiteSpace(input.Sorting)
            ? $"{nameof(Driver.CreationTime)} desc"
            : input.Sorting;

        var items = await AsyncExecuter.ToListAsync(
            queryable
                .OrderBy(sorting)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount));

        return new PagedResultDto<DriverDto>(
            totalCount,
            ObjectMapper.Map<List<Driver>, List<DriverDto>>(items));
    }

    [Authorize(FleetPermissions.Drivers.Create)]
    public async Task<DriverDto> CreateAsync(CreateUpdateDriverDto input)
    {
        var driver = await _driverManager.CreateAsync(
            input.Name,
            input.PhoneNumber,
            input.LicenseNumber,
            input.Status);

        await _driverRepository.InsertAsync(driver, autoSave: true);
        return ObjectMapper.Map<Driver, DriverDto>(driver);
    }

    [Authorize(FleetPermissions.Drivers.Edit)]
    public async Task<DriverDto> UpdateAsync(Guid id, CreateUpdateDriverDto input)
    {
        var driver = await _driverRepository.GetAsync(id);

        await _driverManager.UpdateAsync(
            driver,
            input.Name,
            input.PhoneNumber,
            input.LicenseNumber,
            input.Status);

        await _driverRepository.UpdateAsync(driver, autoSave: true);
        return ObjectMapper.Map<Driver, DriverDto>(driver);
    }

    [Authorize(FleetPermissions.Drivers.Edit)]
    public async Task<DriverDto> UpdateStatusAsync(Guid id, UpdateDriverStatusDto input)
    {
        var driver = await _driverRepository.GetAsync(id);
        driver.SetStatus(input.Status);
        await _driverRepository.UpdateAsync(driver, autoSave: true);
        return ObjectMapper.Map<Driver, DriverDto>(driver);
    }

    [Authorize(FleetPermissions.Drivers.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        await _driverRepository.DeleteAsync(id);
    }

    public async Task<List<DriverLookupDto>> GetLookupAsync(string? filter = null)
    {
        var query = (await _driverRepository.GetQueryableAsync())
            .Where(x => x.Status == DriverStatus.Active);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.Name.Contains(term) ||
                x.PhoneNumber.Contains(term) ||
                x.LicenseNumber.Contains(term));
        }

        var items = await AsyncExecuter.ToListAsync(
            query.OrderBy(x => x.Name).Take(50));

        return ObjectMapper.Map<List<Driver>, List<DriverLookupDto>>(items);
    }
}
