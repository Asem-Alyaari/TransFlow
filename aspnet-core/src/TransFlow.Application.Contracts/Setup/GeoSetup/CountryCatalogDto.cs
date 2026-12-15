namespace TransFlow.Setup.GeoSetup;

public class CountryCatalogDto
{
    public string Name { get; set; } = string.Empty;
    public string ForeignName { get; set; } = string.Empty;
    public string StandardCode { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;
    public string? Nationality { get; set; }
    public string? ForeignNationality { get; set; }
}
