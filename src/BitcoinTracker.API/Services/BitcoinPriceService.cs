using System.Globalization;
using System.Text.Json;
using BitcoinTracker.Shared.DTOs;

namespace BitcoinTracker.API.Services;

/// <summary>
/// Služba pro získávání aktuální ceny Bitcoinu z CoinDesk a ČNB
/// </summary>
public class BitcoinPriceService : IBitcoinPriceService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BitcoinPriceService> _logger;
    private const string CoinDeskUrl = "https://data-api.coindesk.com/spot/v1/latest/tick?market=coinbase&instruments=BTC-EUR";
    private const string CnbUrl = "https://www.cnb.cz/cs/financni-trhy/devizovy-trh/kurzy-devizoveho-trhu/kurzy-devizoveho-trhu/denni_kurz.txt";

    public BitcoinPriceService(HttpClient httpClient, ILogger<BitcoinPriceService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> GetBtcEurPriceAsync()
    {
        try
        {
            _logger.LogInformation("Získávání BTC/EUR ceny z CoinDesk API");

            var response = await _httpClient.GetStringAsync(CoinDeskUrl);
            var coinDeskResponse = JsonSerializer.Deserialize<CoinDeskResponse>(response);

            if (coinDeskResponse?.Data?.BtcEur?.Price == null)
            {
                throw new InvalidOperationException("Nepodařilo se získat cenu BTC/EUR z CoinDesk API");
            }

            var price = coinDeskResponse.Data.BtcEur.Price;
            _logger.LogInformation("BTC/EUR cena získána: {Price}", price);

            return price;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při získávání BTC/EUR ceny");
            throw;
        }
    }

    public async Task<decimal> GetEurCzkExchangeRateAsync()
    {
        try
        {
            _logger.LogInformation("Získávání EUR/CZK kurzu z ČNB API");

            var response = await _httpClient.GetStringAsync(CnbUrl);
            var lines = response.Split('\n');

            // ČNB formát: řádek 1 - datum, řádek 2 - hlavička, další řádky - data
            // Formát: země|měna|množství|kód|kurz
            foreach (var line in lines.Skip(2))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split('|');
                if (parts.Length >= 5 && parts[3] == "EUR")
                {
                    var amountStr = parts[2].Replace(" ", "");
                    var rateStr = parts[4].Replace(",", ".");

                    if (int.TryParse(amountStr, out int amount) &&
                        decimal.TryParse(rateStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal rate))
                    {
                        var eurCzkRate = rate / amount;
                        _logger.LogInformation("EUR/CZK kurz získán: {Rate}", eurCzkRate);
                        return eurCzkRate;
                    }
                }
            }

            throw new InvalidOperationException("Nepodařilo se najít EUR kurz v datech z ČNB");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při získávání EUR/CZK kurzu");
            throw;
        }
    }

    public async Task<LiveBitcoinDataDto> GetLiveDataAsync()
    {
        try
        {
            _logger.LogInformation("Získávání živých dat o ceně Bitcoinu");

            var btcEurTask = GetBtcEurPriceAsync();
            var eurCzkTask = GetEurCzkExchangeRateAsync();

            await Task.WhenAll(btcEurTask, eurCzkTask);

            var btcEur = await btcEurTask;
            var eurCzk = await eurCzkTask;
            var btcCzk = btcEur * eurCzk;

            _logger.LogInformation("Živá data získána - BTC/EUR: {BtcEur}, EUR/CZK: {EurCzk}, BTC/CZK: {BtcCzk}",
                btcEur, eurCzk, btcCzk);

            return new LiveBitcoinDataDto
            {
                PriceBtcEur = btcEur,
                ExchangeRateEurCzk = eurCzk,
                PriceBtcCzk = btcCzk,
                Timestamp = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při získávání živých dat");
            throw;
        }
    }
}
