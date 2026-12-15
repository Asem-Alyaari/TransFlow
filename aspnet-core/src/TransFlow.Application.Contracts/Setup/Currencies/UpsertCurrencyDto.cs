using System;

namespace TransFlow.Setup.Currencies;

public class UpsertCurrencyDto
{
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ForeignName { get; set; }
    public string StandardCode { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? SubunitName { get; set; }
    public string? ForeignSubunitName { get; set; }
    public decimal ExchangeRate { get; set; } = 1m;
    public decimal MaxExchangeRate { get; set; }
    public decimal MinExchangeRate { get; set; }
    public bool IsActive { get; set; } = true;
}
