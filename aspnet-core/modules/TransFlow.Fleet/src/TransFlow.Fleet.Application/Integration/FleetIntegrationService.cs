using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Vehicles;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TransFlow.Fleet.Integration;

[IntegrationService]
public class FleetIntegrationService : ApplicationService, IFleetIntegrationService
{
    private readonly IRepository<Vehicle, Guid> _vehicleRepository;
    private readonly IRepository<Driver, Guid> _driverRepository;

    public FleetIntegrationService(
        IRepository<Vehicle, Guid> vehicleRepository,
        IRepository<Driver, Guid> driverRepository)
    {
        _vehicleRepository = vehicleRepository;
        _driverRepository = driverRepository;
    }

    public async Task<List<FleetVehicleLookupDto>> GetActiveVehiclesAsync()
    {
        var query = (await _vehicleRepository.GetQueryableAsync())
            .Where(x => x.Status == VehicleStatus.Available || x.Status == VehicleStatus.OnTrip)
            .OrderBy(x => x.PlateNumber);

        var items = await AsyncExecuter.ToListAsync(query);

        return items.Select(x => new FleetVehicleLookupDto
        {
            Id = x.Id,
            PlateNumber = x.PlateNumber,
            Type = x.Type,
            Capacity = x.Capacity,
            SeatLayout = "Standard 2+2",
            Status = x.Status,
        }).ToList();
    }

    public async Task<List<FleetDriverLookupDto>> GetActiveDriversAsync()
    {
        var query = (await _driverRepository.GetQueryableAsync())
            .Where(x => x.Status == DriverStatus.Active)
            .OrderBy(x => x.Name);

        var items = await AsyncExecuter.ToListAsync(query);

        return items.Select(x => new FleetDriverLookupDto
        {
            Id = x.Id,
            Name = x.Name,
            PhoneNumber = x.PhoneNumber,
            LicenseNumber = x.LicenseNumber,
            Status = x.Status,
        }).ToList();
    }

    public async Task<FleetVehicleLookupDto?> FindVehicleAsync(Guid id)
    {
        var vehicle = await _vehicleRepository.FindAsync(id);
        if (vehicle == null)
        {
            return null;
        }

        return new FleetVehicleLookupDto
        {
            Id = vehicle.Id,
            PlateNumber = vehicle.PlateNumber,
            Type = vehicle.Type,
            Capacity = vehicle.Capacity,
            SeatLayout = "Standard 2+2",
            Status = vehicle.Status,
        };
    }

    public async Task<FleetDriverLookupDto?> FindDriverAsync(Guid id)
    {
        var driver = await _driverRepository.FindAsync(id);
        if (driver == null)
        {
            return null;
        }

        return new FleetDriverLookupDto
        {
            Id = driver.Id,
            Name = driver.Name,
            PhoneNumber = driver.PhoneNumber,
            LicenseNumber = driver.LicenseNumber,
            Status = driver.Status,
        };
    }

    public async Task<FleetAndDriverSummaryDto> GetFleetAndDriverSummaryAsync()
    {
        var vehicleCounts = await AsyncExecuter.ToListAsync(
            (await _vehicleRepository.GetQueryableAsync())
                .GroupBy(v => v.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() }));

        var driverCounts = await AsyncExecuter.ToListAsync(
            (await _driverRepository.GetQueryableAsync())
                .GroupBy(d => d.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() }));

        var availableVehicles = vehicleCounts.FirstOrDefault(x => x.Status == VehicleStatus.Available)?.Count ?? 0;
        var onTripVehicles = vehicleCounts.FirstOrDefault(x => x.Status == VehicleStatus.OnTrip)?.Count ?? 0;
        var maintenanceVehicles = vehicleCounts.FirstOrDefault(x => x.Status == VehicleStatus.Maintenance)?.Count ?? 0;

        var activeDrivers = driverCounts.FirstOrDefault(x => x.Status == DriverStatus.Active)?.Count ?? 0;
        var inactiveDrivers = driverCounts.FirstOrDefault(x => x.Status == DriverStatus.Inactive)?.Count ?? 0;

        return new FleetAndDriverSummaryDto
        {
            TotalVehicles = availableVehicles + onTripVehicles + maintenanceVehicles,
            ActiveVehicles = availableVehicles + onTripVehicles,
            MaintenanceVehicles = maintenanceVehicles,
            InactiveVehicles = 0,
            TotalDrivers = activeDrivers + inactiveDrivers,
            ActiveDrivers = activeDrivers,
            OffDutyDrivers = inactiveDrivers,
            OnLeaveDrivers = 0,
            ExpiringLicensesCount = 0,
        };
    }
}
