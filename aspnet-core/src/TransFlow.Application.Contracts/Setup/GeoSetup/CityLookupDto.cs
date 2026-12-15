using System;

namespace TransFlow.Setup.GeoSetup;

public class CityLookupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid CountryId { get; set; }
}
