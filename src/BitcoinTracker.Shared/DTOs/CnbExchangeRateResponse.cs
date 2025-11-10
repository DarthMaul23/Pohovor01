namespace BitcoinTracker.Shared.DTOs;

/// <summary>
/// Response z ČNB API pro směnné kurzy
/// </summary>
public class CnbExchangeRateResponse
{
    public decimal EurCzkRate { get; set; }
    public DateTime Date { get; set; }
}
