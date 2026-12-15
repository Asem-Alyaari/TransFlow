using System;

namespace TransFlow.Setup.GeoSetup;

public class UpsertCityDto
{
    public Guid? Id { get; set; }
    public Guid CountryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ForeignName { get; set; }
    public string? StandardCode { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? PhoneAreaCode { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsActive { get; set; } = true;
}
