namespace BitcoinTracker.Shared.DTOs;

/// <summary>
/// DTO pro přenos dat o ceně Bitcoinu mezi API a klientem
/// </summary>
public class BitcoinPriceDto
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public decimal PriceBtcEur { get; set; }
    public decimal ExchangeRateEurCzk { get; set; }
    public decimal PriceBtcCzk { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO pro vytvoření/aktualizaci záznamu ceny
/// </summary>
public class CreateBitcoinPriceDto
{
    public string Note { get; set; } = string.Empty;
}

/// <summary>
/// DTO pro aktualizaci poznámky
/// </summary>
public class UpdateNoteDto
{
    public int Id { get; set; }
    public string Note { get; set; } = string.Empty;
}

/// <summary>
/// DTO pro živá data (Live Data)
/// </summary>
public class LiveBitcoinDataDto
{
    public decimal PriceBtcEur { get; set; }
    public decimal ExchangeRateEurCzk { get; set; }
    public decimal PriceBtcCzk { get; set; }
    public DateTime Timestamp { get; set; }
}
