# Bitcoin Tracker

Webová aplikace pro sledování a správu kurzu Bitcoinu v reálném čase. Aplikace získává aktuální kurz BTC/EUR z CoinDesk API, převádí ho na BTC/CZK pomocí ČNB API a umožňuje ukládání a správu historických dat.

## Funkcionalita

### 1. Live Data - Zobrazení aktuálního kurzu
- Pravidelné získávání aktuální ceny BTC/EUR z CoinDesk API
- Automatický převod na BTC/CZK pomocí směnného kurzu z ČNB
- Zobrazení dat v přehledných kartách
- Možnost uložení aktuálních dat do databáze s poznámkou

### 2. Saved Data - Správa uložených záznamů
- Zobrazení všech uložených záznamů v tabulce
- Editovatelný sloupec "Poznámka" s validací (povinné pole)
- Filtrování záznamů podle poznámky
- Řazení podle všech sloupců (kliknutím na záhlaví)
- Hromadné označování a mazání záznamů s potvrzením
- Uložení změn poznámek

### 3. Bonus - Vizualizace grafem
- Interaktivní graf vývoje ceny Bitcoinu v čase
- Využití Chart.js knihovny
- Responzivní design

## Technologie

### Backend
- **ASP.NET Core 9.0** - Web API
- **Entity Framework Core 9.0** - ORM s Code First přístupem
- **Microsoft SQL Server 2022** - Databáze
- **Serilog** - Strukturované logování do konzole a souborů

### Frontend
- **Blazor Server** - Interaktivní webové UI
- **Bootstrap 5** - Responzivní design
- **Chart.js 4.4** - Vizualizace dat

### DevOps
- **Docker & Docker Compose** - Kontejnerizace aplikace
- **Swagger/OpenAPI** - API dokumentace

## Architektura

Projekt je rozdělen na tři části:

```
BitcoinTracker/
├── src/
│   ├── BitcoinTracker.API/          # Backend REST API
│   ├── BitcoinTracker.Web/          # Frontend Blazor aplikace
│   └── BitcoinTracker.Shared/       # Sdílené modely a DTOs
├── database/                        # T-SQL skripty
├── docker-compose.yml               # Docker Compose konfigurace
└── README.md
```

### SOLID principy
- **Single Responsibility** - Každá třída má jednu odpovědnost (Services, Controllers, DTOs)
- **Open/Closed** - Rozšiřitelné pomocí interface (IBitcoinPriceService)
- **Liskov Substitution** - Interface a implementace jsou zaměnitelné
- **Interface Segregation** - Malé, specifické interface
- **Dependency Inversion** - Závislost na abstrakcích (DI container)

## Spuštění aplikace

### Požadavky
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

**Poznámka pro Apple Silicon (M1/M2/M3):** Projekt je plně optimalizován pro ARM64. Používá Azure SQL Edge místo SQL Server. Viz [APPLE-SILICON.md](APPLE-SILICON.md) pro detaily.

### Pomocí Docker Compose (Doporučeno)

1. Naklonujte repozitář:
   ```bash
   git clone <repository-url>
   cd BitcoinTracker
   ```

2. Spusťte aplikaci pomocí Docker Compose:
   ```bash
   docker compose up --build
   ```

3. Otevřete prohlížeč:
   - **Web aplikace**: http://localhost:5001
   - **API**: http://localhost:5000
   - **Swagger UI**: http://localhost:5000/swagger

4. Vypnutí aplikace:
   ```bash
   docker compose down
   ```

### Manuální spuštění (bez Dockeru)

#### 1. Spuštění SQL Serveru

Pomocí Dockeru:
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 --name bitcoin-sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

Nebo použijte lokální SQL Server instanci.

#### 2. Spuštění API

```bash
cd src/BitcoinTracker.API
dotnet restore
dotnet ef database update  # Vytvoří databázi a tabulky
dotnet run
```

API bude dostupné na: http://localhost:5000

#### 3. Spuštění Web aplikace

V novém terminálu:
```bash
cd src/BitcoinTracker.Web
dotnet restore
dotnet run
```

Web aplikace bude dostupná na: http://localhost:5001

## API Endpointy

### GET /api/bitcoin/live
Získá aktuální živá data o ceně Bitcoinu.

**Response:**
```json
{
  "priceBtcEur": 85000.00,
  "exchangeRateEurCzk": 25.15,
  "priceBtcCzk": 2137750.00,
  "timestamp": "2024-01-10T12:00:00Z"
}
```

### POST /api/bitcoin/save
Uloží aktuální cenu do databáze.

**Request:**
```json
{
  "note": "Poznámka k záznamu"
}
```

**Response:**
```json
{
  "id": 1,
  "timestamp": "2024-01-10T12:00:00Z",
  "priceBtcEur": 85000.00,
  "exchangeRateEurCzk": 25.15,
  "priceBtcCzk": 2137750.00,
  "note": "Poznámka k záznamu",
  "createdAt": "2024-01-10T12:00:00Z"
}
```

### GET /api/bitcoin/saved
Získá všechny uložené záznamy.

**Response:**
```json
[
  {
    "id": 1,
    "timestamp": "2024-01-10T12:00:00Z",
    "priceBtcEur": 85000.00,
    "exchangeRateEurCzk": 25.15,
    "priceBtcCzk": 2137750.00,
    "note": "Poznámka",
    "createdAt": "2024-01-10T12:00:00Z"
  }
]
```

### GET /api/bitcoin/{id}
Získá záznam podle ID.

### PUT /api/bitcoin/update-note
Aktualizuje poznámku u záznamu.

**Request:**
```json
{
  "id": 1,
  "note": "Aktualizovaná poznámka"
}
```

### DELETE /api/bitcoin/delete
Smaže vybrané záznamy.

**Request:**
```json
[1, 2, 3]
```

## Testování pomocí cURL

### Získání živých dat
```bash
curl -X GET "http://localhost:5000/api/bitcoin/live"
```

### Uložení ceny
```bash
curl -X POST "http://localhost:5000/api/bitcoin/save" \
  -H "Content-Type: application/json" \
  -d '{"note":"Test poznámka"}'
```

### Získání uložených dat
```bash
curl -X GET "http://localhost:5000/api/bitcoin/saved"
```

### Aktualizace poznámky
```bash
curl -X PUT "http://localhost:5000/api/bitcoin/update-note" \
  -H "Content-Type: application/json" \
  -d '{"id":1,"note":"Nová poznámka"}'
```

### Smazání záznamů
```bash
curl -X DELETE "http://localhost:5000/api/bitcoin/delete" \
  -H "Content-Type: application/json" \
  -d '[1,2,3]'
```

## Databázová struktura

### Tabulka BitcoinPrices

| Sloupec | Typ | Popis |
|---------|-----|-------|
| Id | INT IDENTITY | Primární klíč |
| Timestamp | DATETIME2 | Časové razítko získání ceny |
| PriceBtcEur | DECIMAL(18,2) | Cena BTC v EUR |
| ExchangeRateEurCzk | DECIMAL(18,4) | Směnný kurz EUR/CZK |
| PriceBtcCzk | DECIMAL(18,2) | Vypočtená cena BTC v CZK |
| Note | NVARCHAR(500) | Poznámka (povinná) |
| CreatedAt | DATETIME2 | Datum vytvoření záznamu |

### T-SQL Skripty

V adresáři `database/` naleznete:
- `01_create_database.sql` - Vytvoření databáze a tabulek
- `02_stored_procedures.sql` - Stored procedures pro správu dat
- `03_sample_data.sql` - Ukázková data pro testování

## Logování

Aplikace používá Serilog pro strukturované logování:
- **Konzole** - Výstup logů do konzole
- **Soubory** - Rotované logy v adresáři `logs/`
  - `bitcoin-tracker-YYYYMMDD.log`

## Konfigurace

### API (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=BitcoinTrackerDB;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    }
  }
}
```

### Web (appsettings.json)

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

## Ukázky použití

### 1. Zobrazení aktuálního kurzu
1. Otevřete http://localhost:5001
2. Klikněte na "Live Data" v menu
3. Zobrazí se aktuální kurz BTC/EUR, EUR/CZK a BTC/CZK
4. Kliknutím na "Uložit data" otevřete formulář
5. Vyplňte poznámku a uložte

### 2. Správa uložených dat
1. Klikněte na "Saved Data" v menu
2. Zobrazí se tabulka všech uložených záznamů
3. Kliknutím na záhlaví sloupce můžete řadit data
4. Upravte poznámku přímo v tabulce
5. Označte záznamy checkboxem a smažte je tlačítkem "Smazat vybrané"

### 3. Zobrazení grafu
1. Na domovské stránce klikněte na "Zobrazit graf"
2. Zobrazí se interaktivní graf vývoje ceny

## Bezpečnost

- API používá CORS pro povolení požadavků z frontend aplikace
- SQL injection ochrana pomocí Entity Framework parametrizovaných dotazů
- XSS ochrana díky Blazor automatickému escapování
- Validace vstupů na straně API i UI

## Výkonnostní optimalizace

- Indexy na databázových sloupcích `Timestamp` a `CreatedAt`
- Asynchronní zpracování HTTP požadavků
- Paralelní volání CoinDesk a ČNB API
- Caching v HttpClient

## Budoucí vylepšení

- [ ] Autentifikace a autorizace uživatelů
- [ ] Plánované úlohy pro automatické ukládání cen (Hangfire/Quartz)
- [ ] Export dat do CSV/Excel
- [ ] Notifikace při změně ceny o určité procento
- [ ] Podpora více kryptoměn
- [ ] Real-time aktualizace pomocí SignalR
- [ ] Unit a integrační testy
- [ ] CI/CD pipeline

## Autor

František Moucha

## Licence

Tento projekt je vytvořen jako testovací úkol.
# Pohovor01
# Pohovor01
