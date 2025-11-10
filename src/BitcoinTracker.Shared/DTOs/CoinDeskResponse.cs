using System.Text.Json.Serialization;

namespace BitcoinTracker.Shared.DTOs;

/// <summary>
/// Response z CoinDesk API
/// </summary>
public class CoinDeskResponse
{
    [JsonPropertyName("Data")]
    public CoinDeskData? Data { get; set; }
}

public class CoinDeskData
{
    [JsonPropertyName("BTC-EUR")]
    public BtcEurTicker? BtcEur { get; set; }
}

public class BtcEurTicker
{
    [JsonPropertyName("PRICE")]
    public decimal Price { get; set; }

    [JsonPropertyName("PRICE_LAST_UPDATE_TS")]
    public long Timestamp { get; set; }
}
