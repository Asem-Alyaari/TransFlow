namespace TransFlow.Setup.GeoSetup;

public class CityCatalogDto
{
    public string Name { get; set; } = string.Empty;
    public string ForeignName { get; set; } = string.Empty;
    public string? StandardCode { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? PhoneAreaCode { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}
