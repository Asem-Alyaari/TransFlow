namespace TransFlow.Setup.Currencies;

public class CurrencyCatalogDto
{
    public string Name { get; set; } = string.Empty;
    public string ForeignName { get; set; } = string.Empty;
    public string StandardCode { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? SubunitName { get; set; }
    public string? ForeignSubunitName { get; set; }
}
