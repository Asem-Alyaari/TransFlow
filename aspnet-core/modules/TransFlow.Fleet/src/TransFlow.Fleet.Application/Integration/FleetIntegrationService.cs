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
}
