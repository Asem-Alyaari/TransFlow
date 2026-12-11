using Riok.Mapperly.Abstractions;
using TransFlow.Fleet.Drivers;
using TransFlow.Fleet.VehicleServices;
using TransFlow.Fleet.VehicleTypes;
using Volo.Abp.Mapperly;

namespace TransFlow.Fleet;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DriverToDriverDtoMapper : MapperBase<Driver, DriverDto>
{
    public override partial DriverDto Map(Driver source);

    public override partial void Map(Driver source, DriverDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DriverToDriverLookupDtoMapper : MapperBase<Driver, DriverLookupDto>
{
    public override partial DriverLookupDto Map(Driver source);

    public override partial void Map(Driver source, DriverLookupDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VehicleTypeToVehicleTypeDtoMapper : MapperBase<VehicleType, VehicleTypeDto>
{
    public override partial VehicleTypeDto Map(VehicleType source);

    public override partial void Map(VehicleType source, VehicleTypeDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VehicleTypeToVehicleTypeLookupDtoMapper : MapperBase<VehicleType, VehicleTypeLookupDto>
{
    public override partial VehicleTypeLookupDto Map(VehicleType source);

    public override partial void Map(VehicleType source, VehicleTypeLookupDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VehicleServiceToVehicleServiceDtoMapper : MapperBase<VehicleService, VehicleServiceDto>
{
    public override partial VehicleServiceDto Map(VehicleService source);

    public override partial void Map(VehicleService source, VehicleServiceDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VehicleServiceToVehicleServiceLookupDtoMapper : MapperBase<VehicleService, VehicleServiceLookupDto>
{
    public override partial VehicleServiceLookupDto Map(VehicleService source);

    public override partial void Map(VehicleService source, VehicleServiceLookupDto destination);
}
