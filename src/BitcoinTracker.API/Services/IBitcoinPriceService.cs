using BitcoinTracker.Shared.DTOs;

namespace BitcoinTracker.API.Services;

/// <summary>
/// Rozhraní pro službu získávání aktuální ceny Bitcoinu
/// </summary>
public interface IBitcoinPriceService
{
    /// <summary>
    /// Získá aktuální cenu BTC v EUR z CoinDesk API
    /// </summary>
    Task<decimal> GetBtcEurPriceAsync();

    /// <summary>
    /// Získá aktuální směnný kurz EUR/CZK z ČNB API
    /// </summary>
    Task<decimal> GetEurCzkExchangeRateAsync();

    /// <summary>
    /// Získá kompletní živá data (BTC/EUR, EUR/CZK, BTC/CZK)
    /// </summary>
    Task<LiveBitcoinDataDto> GetLiveDataAsync();
}
