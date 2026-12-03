namespace TransFlow.Fleet.Integration;

public class FleetAndDriverSummaryDto
{
    public int TotalVehicles { get; set; }
    public int ActiveVehicles { get; set; }
    public int MaintenanceVehicles { get; set; }
    public int InactiveVehicles { get; set; }

    public int TotalDrivers { get; set; }
    public int ActiveDrivers { get; set; }
    public int OffDutyDrivers { get; set; }
    public int OnLeaveDrivers { get; set; }
    public int ExpiringLicensesCount { get; set; }
}
