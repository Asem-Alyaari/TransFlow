using System;

namespace TransFlow.Setup.Currencies;

public class CurrencyLookupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}
