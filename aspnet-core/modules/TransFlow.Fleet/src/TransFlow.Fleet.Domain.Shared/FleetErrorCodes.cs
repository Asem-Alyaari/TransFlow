namespace TransFlow.Fleet;

public static class FleetErrorCodes
{
    public const string DuplicatePlateNumber = "Fleet:00001";
    public const string DuplicateLicenseNumber = "Fleet:00002";
    public const string InvalidCapacity = "Fleet:00003";
    public const string InvalidCargoCapacity = "Fleet:00004";
    public const string DuplicateVehicleTypeName = "Fleet:00005";
    public const string VehicleTypeInUse = "Fleet:00006";
    public const string DuplicateVehicleServiceName = "Fleet:00007";
    public const string VehicleServiceInUse = "Fleet:00008";
    public const string DuplicateVehicleGroupName = "Fleet:00009";
    public const string VehicleGroupInUse = "Fleet:00010";
    public const string VehicleGroupMustHaveSeats = "Fleet:00011";
    public const string InvalidSeatLayoutJson = "Fleet:00012";
    public const string InvalidDecksCount = "Fleet:00013";
    public const string DuplicateVehicleNumber = "Fleet:00014";
    public const string SameDefaultDriversNotAllowed = "Fleet:00015";
    public const string InvalidManufactureYear = "Fleet:00016";
    public const string VehicleGroupNotFound = "Fleet:00017";
    public const string DriverNotFound = "Fleet:00018";
    public const string DuplicateVehicleGroupService = "Fleet:00019";
    public const string InvalidOdometer = "Fleet:00020";
    public const string VehicleTypeNotFound = "Fleet:00021";
    public const string VehicleServiceNotFound = "Fleet:00022";
}
