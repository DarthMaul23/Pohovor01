using System.ComponentModel.DataAnnotations;

namespace BitcoinTracker.Shared.Models;

/// <summary>
/// Reprezentuje záznam o ceně Bitcoinu v databázi
/// </summary>
public class BitcoinPrice
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Datum a čas získání ceny
    /// </summary>
    [Required]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Cena BTC v EUR
    /// </summary>
    [Required]
    public decimal PriceBtcEur { get; set; }

    /// <summary>
    /// Směnný kurz EUR/CZK z ČNB
    /// </summary>
    [Required]
    public decimal ExchangeRateEurCzk { get; set; }

    /// <summary>
    /// Vypočtená cena BTC v CZK
    /// </summary>
    [Required]
    public decimal PriceBtcCzk { get; set; }

    /// <summary>
    /// Poznámka k záznamu (editovatelná uživatelem)
    /// </summary>
    [Required(ErrorMessage = "Poznámka je povinná")]
    [StringLength(500, ErrorMessage = "Poznámka může mít maximálně 500 znaků")]
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// Datum vytvoření záznamu
    /// </summary>
    [Required]
    public DateTime CreatedAt { get; set; }
}
