namespace BitcoinTracker.Web.Services;

public class LocalizationService
{
    private string _currentLanguage = "cs";
    public event Action? OnLanguageChanged;

    private readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        ["cs"] = new Dictionary<string, string>
        {
            // Home
            ["home.title"] = "Bitcoin Tracker",
            ["home.subtitle"] = "Aplikace pro sledování kurzu Bitcoinu v reálném čase",
            ["home.description"] = "Tato aplikace umožňuje sledovat aktuální kurz BTC/EUR, převádět ho na BTC/CZK pomocí ČNB API a ukládat historická data.",
            ["home.liveData"] = "Aktuální data",
            ["home.liveData.desc"] = "Zobrazení aktuálního kurzu Bitcoinu s možností uložení do databáze.",
            ["home.savedData"] = "Uložená data",
            ["home.savedData.desc"] = "Správa uložených záznamů s možností editace poznámek a mazání.",
            ["home.chart.title"] = "Historický vývoj ceny Bitcoinu (BTC/CZK)",
            ["home.chart.records"] = "Zobrazeno záznamů",
            ["home.chart.lastUpdate"] = "Poslední aktualizace",
            ["home.chart.noData"] = "Žádná data pro zobrazení grafu. Přejděte na",
            ["home.chart.noData.link"] = "Aktuální data",
            ["home.chart.noData.suffix"] = "a uložte nějaká data.",

            // Buttons
            ["btn.view"] = "Zobrazit",
            ["btn.refresh"] = "Obnovit",
            ["btn.refreshData"] = "Obnovit data",
            ["btn.save"] = "Uložit",
            ["btn.saveData"] = "Uložit data",
            ["btn.cancel"] = "Zrušit",
            ["btn.delete"] = "Smazat vybrané",
            ["btn.saveChanges"] = "Uložit změny",

            // Live Data
            ["liveData.title"] = "Aktuální kurz Bitcoinu",
            ["liveData.lastUpdate"] = "Poslední aktualizace",
            ["liveData.loading"] = "Načítání dat...",
            ["liveData.error"] = "Nepodařilo se načíst data. Zkontrolujte připojení k API.",
            ["liveData.tryAgain"] = "Zkusit znovu",

            // Modal
            ["modal.save.title"] = "Uložit aktuální data",
            ["modal.note.label"] = "Poznámka (povinná)",
            ["modal.note.placeholder"] = "Zadejte poznámku k uloženým datům...",
            ["modal.note.maxLength"] = "Max 500 znaků",
            ["modal.note.required"] = "Poznámka je povinná",
            ["modal.success"] = "Data byla úspěšně uložena!",
            ["modal.error.failed"] = "Nepodařilo se uložit data",
            ["modal.error.exception"] = "Chyba při ukládání dat",

            // Saved Data
            ["savedData.title"] = "Uložené záznamy",
            ["savedData.search"] = "Hledat v poznámkách:",
            ["savedData.searchPlaceholder"] = "Zadejte text pro vyhledávání...",
            ["savedData.noData"] = "Žádné uložené záznamy.",
            ["savedData.showing"] = "Zobrazeno",
            ["savedData.of"] = "z",
            ["savedData.records"] = "záznamů",
            ["savedData.error.noteRequired"] = "Poznámka pro záznam ID {id} je povinná",
            ["savedData.success.changesSaved"] = "Změny byly úspěšně uloženy!",
            ["savedData.error.saveChanges"] = "Chyba při ukládání změn",
            ["savedData.confirm.delete"] = "Opravdu chcete smazat {count} vybraných záznamů? Tato akce je nevratná.",
            ["savedData.success.deleted"] = "Úspěšně smazáno {count} záznamů",
            ["savedData.error.deleteFailed"] = "Nepodařilo se smazat záznamy",
            ["savedData.error.deleteException"] = "Chyba při mazání záznamů",

            // Table headers
            ["table.id"] = "ID",
            ["table.timestamp"] = "Časové razítko",
            ["table.btcEur"] = "BTC/EUR",
            ["table.eurCzk"] = "EUR/CZK",
            ["table.btcCzk"] = "BTC/CZK",
            ["table.note"] = "Poznámka (editovatelná)",
            ["table.created"] = "Vytvořeno",

            // Tech Info
            ["tech.title"] = "Technické informace",
            ["tech.backend"] = "Backend",
            ["tech.frontend"] = "Frontend",
            ["tech.database"] = "Databáze",
            ["tech.orm"] = "ORM",
            ["tech.logging"] = "Logování",
            ["tech.externalApi"] = "Externí API",
            ["tech.visualization"] = "Vizualizace"
        },
        ["en"] = new Dictionary<string, string>
        {
            // Home
            ["home.title"] = "Bitcoin Tracker",
            ["home.subtitle"] = "Real-time Bitcoin price tracking application",
            ["home.description"] = "This application allows you to monitor the current BTC/EUR rate, convert it to BTC/CZK using the CNB API, and store historical data.",
            ["home.liveData"] = "Live Data",
            ["home.liveData.desc"] = "Display current Bitcoin price with the ability to save to database.",
            ["home.savedData"] = "Saved Data",
            ["home.savedData.desc"] = "Manage saved records with the ability to edit notes and delete.",
            ["home.chart.title"] = "Historical Bitcoin Price Development (BTC/CZK)",
            ["home.chart.records"] = "Displayed records",
            ["home.chart.lastUpdate"] = "Last update",
            ["home.chart.noData"] = "No data to display chart. Go to",
            ["home.chart.noData.link"] = "Live Data",
            ["home.chart.noData.suffix"] = "and save some data.",

            // Buttons
            ["btn.view"] = "View",
            ["btn.refresh"] = "Refresh",
            ["btn.refreshData"] = "Refresh data",
            ["btn.save"] = "Save",
            ["btn.saveData"] = "Save data",
            ["btn.cancel"] = "Cancel",
            ["btn.delete"] = "Delete selected",
            ["btn.saveChanges"] = "Save changes",

            // Live Data
            ["liveData.title"] = "Current Bitcoin Price",
            ["liveData.lastUpdate"] = "Last update",
            ["liveData.loading"] = "Loading data...",
            ["liveData.error"] = "Failed to load data. Check API connection.",
            ["liveData.tryAgain"] = "Try again",

            // Modal
            ["modal.save.title"] = "Save current data",
            ["modal.note.label"] = "Note (required)",
            ["modal.note.placeholder"] = "Enter a note for the saved data...",
            ["modal.note.maxLength"] = "Max 500 characters",
            ["modal.note.required"] = "Note is required",
            ["modal.success"] = "Data saved successfully!",
            ["modal.error.failed"] = "Failed to save data",
            ["modal.error.exception"] = "Error saving data",

            // Saved Data
            ["savedData.title"] = "Saved Records",
            ["savedData.search"] = "Search in notes:",
            ["savedData.searchPlaceholder"] = "Enter text to search...",
            ["savedData.noData"] = "No saved records.",
            ["savedData.showing"] = "Showing",
            ["savedData.of"] = "of",
            ["savedData.records"] = "records",
            ["savedData.error.noteRequired"] = "Note for record ID {id} is required",
            ["savedData.success.changesSaved"] = "Changes saved successfully!",
            ["savedData.error.saveChanges"] = "Error saving changes",
            ["savedData.confirm.delete"] = "Are you sure you want to delete {count} selected records? This action is irreversible.",
            ["savedData.success.deleted"] = "Successfully deleted {count} records",
            ["savedData.error.deleteFailed"] = "Failed to delete records",
            ["savedData.error.deleteException"] = "Error deleting records",

            // Table headers
            ["table.id"] = "ID",
            ["table.timestamp"] = "Timestamp",
            ["table.btcEur"] = "BTC/EUR",
            ["table.eurCzk"] = "EUR/CZK",
            ["table.btcCzk"] = "BTC/CZK",
            ["table.note"] = "Note (editable)",
            ["table.created"] = "Created",

            // Tech Info
            ["tech.title"] = "Technical Information",
            ["tech.backend"] = "Backend",
            ["tech.frontend"] = "Frontend",
            ["tech.database"] = "Database",
            ["tech.orm"] = "ORM",
            ["tech.logging"] = "Logging",
            ["tech.externalApi"] = "External API",
            ["tech.visualization"] = "Visualization"
        }
    };

    public string CurrentLanguage => _currentLanguage;

    public void SetLanguage(string language)
    {
        if (_translations.ContainsKey(language))
        {
            _currentLanguage = language;
            OnLanguageChanged?.Invoke();
        }
    }

    public string Get(string key)
    {
        if (_translations.TryGetValue(_currentLanguage, out var translations))
        {
            if (translations.TryGetValue(key, out var value))
            {
                return value;
            }
        }
        return key; // Return key if translation not found
    }

    public string this[string key] => Get(key);
}
