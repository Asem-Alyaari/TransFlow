using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleGroups;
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
    private readonly IRepository<VehicleGroup, Guid> _vehicleGroupRepository;

    public FleetIntegrationService(
        IRepository<Vehicle, Guid> vehicleRepository,
        IRepository<Driver, Guid> driverRepository,
        IRepository<VehicleGroup, Guid> vehicleGroupRepository)
    {
        _vehicleRepository = vehicleRepository;
        _driverRepository = driverRepository;
        _vehicleGroupRepository = vehicleGroupRepository;
    }

    public async Task<List<FleetVehicleLookupDto>> GetActiveVehiclesAsync()
    {
        var query = (await _vehicleRepository.GetQueryableAsync())
            .Where(x => x.Status == VehicleStatus.Available || x.Status == VehicleStatus.OnTrip)
            .OrderBy(x => x.PlateNumber);

        var items = await AsyncExecuter.ToListAsync(query);
        var groupIds = items
            .Where(v => v.VehicleGroupId.HasValue)
            .Select(v => v.VehicleGroupId!.Value)
            .Distinct()
            .ToList();

        var groupMap = groupIds.Count == 0
            ? new Dictionary<Guid, VehicleGroup>()
            : (await AsyncExecuter.ToListAsync(
                (await _vehicleGroupRepository.GetQueryableAsync())
                    .Where(g => groupIds.Contains(g.Id))))
                .ToDictionary(g => g.Id);

        return items.Select(x =>
        {
            VehicleGroup? group = null;
            if (x.VehicleGroupId.HasValue)
            {
                groupMap.TryGetValue(x.VehicleGroupId.Value, out group);
            }

            return MapVehicleLookup(x, group);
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

        VehicleGroup? group = null;
        if (vehicle.VehicleGroupId.HasValue)
        {
            group = await _vehicleGroupRepository.FindAsync(vehicle.VehicleGroupId.Value, includeDetails: false);
        }

        return MapVehicleLookup(vehicle, group);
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

    private static FleetVehicleLookupDto MapVehicleLookup(Vehicle vehicle, VehicleGroup? group)
    {
        return new FleetVehicleLookupDto
        {
            Id = vehicle.Id,
            VehicleNumber = vehicle.VehicleNumber,
            Name = vehicle.Name,
            PlateNumber = vehicle.PlateNumber,
            Type = vehicle.Type,
            Model = vehicle.Model,
            Capacity = vehicle.Capacity,
            MaxCargoWeightKg = vehicle.MaxCargoWeightKg,
            SeatLayout = group?.Name ?? "Standard 2+2",
            SeatLayoutJson = group?.SeatLayoutJson,
            Status = vehicle.Status,
        };
    }
}
