using BitcoinTracker.API.Data;
using BitcoinTracker.API.Services;
using BitcoinTracker.Shared.DTOs;
using BitcoinTracker.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BitcoinTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BitcoinController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IBitcoinPriceService _bitcoinPriceService;
    private readonly ILogger<BitcoinController> _logger;

    public BitcoinController(
        ApplicationDbContext context,
        IBitcoinPriceService bitcoinPriceService,
        ILogger<BitcoinController> logger)
    {
        _context = context;
        _bitcoinPriceService = bitcoinPriceService;
        _logger = logger;
    }

    /// <summary>
    /// Získá aktuální živá data o ceně Bitcoinu
    /// </summary>
    [HttpGet("live")]
    public async Task<ActionResult<LiveBitcoinDataDto>> GetLiveData()
    {
        try
        {
            var liveData = await _bitcoinPriceService.GetLiveDataAsync();
            return Ok(liveData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při získávání živých dat");
            return StatusCode(500, new { message = "Chyba při získávání dat z externích API", error = ex.Message });
        }
    }

    /// <summary>
    /// Uloží aktuální cenu do databáze
    /// </summary>
    [HttpPost("save")]
    public async Task<ActionResult<BitcoinPriceDto>> SaveCurrentPrice([FromBody] CreateBitcoinPriceDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Note))
            {
                return BadRequest(new { message = "Poznámka je povinná" });
            }

            var liveData = await _bitcoinPriceService.GetLiveDataAsync();

            var bitcoinPrice = new BitcoinPrice
            {
                Timestamp = liveData.Timestamp,
                PriceBtcEur = liveData.PriceBtcEur,
                ExchangeRateEurCzk = liveData.ExchangeRateEurCzk,
                PriceBtcCzk = liveData.PriceBtcCzk,
                Note = dto.Note,
                CreatedAt = DateTime.UtcNow
            };

            _context.BitcoinPrices.Add(bitcoinPrice);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Cena Bitcoinu uložena s ID: {Id}", bitcoinPrice.Id);

            var result = MapToDto(bitcoinPrice);
            return CreatedAtAction(nameof(GetById), new { id = bitcoinPrice.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při ukládání ceny");
            return StatusCode(500, new { message = "Chyba při ukládání dat", error = ex.Message });
        }
    }

    /// <summary>
    /// Získá všechny uložené záznamy
    /// </summary>
    [HttpGet("saved")]
    public async Task<ActionResult<List<BitcoinPriceDto>>> GetSavedPrices()
    {
        try
        {
            var prices = await _context.BitcoinPrices
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var result = prices.Select(MapToDto).ToList();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při načítání uložených cen");
            return StatusCode(500, new { message = "Chyba při načítání dat", error = ex.Message });
        }
    }

    /// <summary>
    /// Získá záznam podle ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BitcoinPriceDto>> GetById(int id)
    {
        try
        {
            var price = await _context.BitcoinPrices.FindAsync(id);

            if (price == null)
            {
                return NotFound(new { message = $"Záznam s ID {id} nebyl nalezen" });
            }

            return Ok(MapToDto(price));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při načítání záznamu {Id}", id);
            return StatusCode(500, new { message = "Chyba při načítání dat", error = ex.Message });
        }
    }

    /// <summary>
    /// Aktualizuje poznámku u záznamu
    /// </summary>
    [HttpPut("update-note")]
    public async Task<ActionResult<BitcoinPriceDto>> UpdateNote([FromBody] UpdateNoteDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Note))
            {
                return BadRequest(new { message = "Poznámka je povinná" });
            }

            var price = await _context.BitcoinPrices.FindAsync(dto.Id);

            if (price == null)
            {
                return NotFound(new { message = $"Záznam s ID {dto.Id} nebyl nalezen" });
            }

            price.Note = dto.Note;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Poznámka aktualizována pro záznam {Id}", dto.Id);

            return Ok(MapToDto(price));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při aktualizaci poznámky pro záznam {Id}", dto.Id);
            return StatusCode(500, new { message = "Chyba při aktualizaci dat", error = ex.Message });
        }
    }

    /// <summary>
    /// Smaže vybrané záznamy
    /// </summary>
    [HttpDelete("delete")]
    public async Task<ActionResult> DeleteRecords([FromBody] List<int> ids)
    {
        try
        {
            if (ids == null || ids.Count == 0)
            {
                return BadRequest(new { message = "Nebyl vybrán žádný záznam ke smazání" });
            }

            var prices = await _context.BitcoinPrices
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            if (prices.Count == 0)
            {
                return NotFound(new { message = "Žádné záznamy nebyly nalezeny" });
            }

            _context.BitcoinPrices.RemoveRange(prices);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Smazáno {Count} záznamů", prices.Count);

            return Ok(new { message = $"Smazáno {prices.Count} záznamů", deletedCount = prices.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chyba při mazání záznamů");
            return StatusCode(500, new { message = "Chyba při mazání dat", error = ex.Message });
        }
    }

    private static BitcoinPriceDto MapToDto(BitcoinPrice price)
    {
        return new BitcoinPriceDto
        {
            Id = price.Id,
            Timestamp = price.Timestamp,
            PriceBtcEur = price.PriceBtcEur,
            ExchangeRateEurCzk = price.ExchangeRateEurCzk,
            PriceBtcCzk = price.PriceBtcCzk,
            Note = price.Note,
            CreatedAt = price.CreatedAt
        };
    }
}
