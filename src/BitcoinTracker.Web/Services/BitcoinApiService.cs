using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BitcoinTracker.Shared.DTOs;

namespace BitcoinTracker.Web.Services;

/// <summary>
/// Služba pro komunikaci s Bitcoin Tracker API
/// </summary>
public class BitcoinApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BitcoinApiService> _logger;

    public BitcoinApiService(HttpClient httpClient, ILogger<BitcoinApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<LiveBitcoinDataDto?> GetLiveDataAsync()
    {
        try
        {
            _logger.LogInformation("Získávání živých dat z API");
            var response = await _httpClient.GetFromJsonAsync<LiveBitcoinDataDto>("api/bitcoin/live");
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při získávání živých dat");
            throw;
        }
    }

    public async Task<BitcoinPriceDto?> SavePriceAsync(CreateBitcoinPriceDto dto)
    {
        try
        {
            _logger.LogInformation("Ukládání ceny do databáze");
            var response = await _httpClient.PostAsJsonAsync("api/bitcoin/save", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<BitcoinPriceDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při ukládání ceny");
            throw;
        }
    }

    public async Task<List<BitcoinPriceDto>> GetSavedPricesAsync()
    {
        try
        {
            _logger.LogInformation("Načítání uložených cen z API");
            var response = await _httpClient.GetFromJsonAsync<List<BitcoinPriceDto>>("api/bitcoin/saved");
            return response ?? new List<BitcoinPriceDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při načítání uložených cen");
            throw;
        }
    }

    public async Task<bool> UpdateNoteAsync(UpdateNoteDto dto)
    {
        try
        {
            _logger.LogInformation("Aktualizace poznámky pro záznam {Id}", dto.Id);
            var response = await _httpClient.PutAsJsonAsync("api/bitcoin/update-note", dto);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při aktualizaci poznámky");
            throw;
        }
    }

    public async Task<bool> DeleteRecordsAsync(List<int> ids)
    {
        try
        {
            _logger.LogInformation("Mazání {Count} záznamů", ids.Count);
            var json = JsonSerializer.Serialize(ids);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.SendAsync(new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri("api/bitcoin/delete", UriKind.Relative),
                Content = content
            });
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při mazání záznamů");
            throw;
        }
    }
}
