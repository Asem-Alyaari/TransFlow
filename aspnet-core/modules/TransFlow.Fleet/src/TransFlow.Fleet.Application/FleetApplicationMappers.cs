using Riok.Mapperly.Abstractions;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.Vehicles;
using Volo.Abp.Mapperly;

namespace TransFlow.Fleet;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VehicleToVehicleDtoMapper : MapperBase<Vehicle, VehicleDto>
{
    public override partial VehicleDto Map(Vehicle source);

    public override partial void Map(Vehicle source, VehicleDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DriverToDriverDtoMapper : MapperBase<Driver, DriverDto>
{
    public override partial DriverDto Map(Driver source);

    public override partial void Map(Driver source, DriverDto destination);
}
