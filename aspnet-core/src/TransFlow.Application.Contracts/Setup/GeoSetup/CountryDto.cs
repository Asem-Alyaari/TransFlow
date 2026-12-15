using System;

namespace TransFlow.Setup.GeoSetup;

public class CountryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ForeignName { get; set; }
    public string StandardCode { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;
    public Guid? CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public string? Nationality { get; set; }
    public string? ForeignNationality { get; set; }
    public bool IsActive { get; set; }
}
