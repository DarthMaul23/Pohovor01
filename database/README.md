# Bitcoin Tracker - Databázové skripty

Tato složka obsahuje T-SQL skripty pro vytvoření a správu databáze Bitcoin Tracker.

## Přehled skriptů

### 01_create_database.sql
- Vytvoří databázi `BitcoinTrackerDB`
- Vytvoří tabulku `BitcoinPrices` s následující strukturou:
  - `Id` - Primární klíč (IDENTITY)
  - `Timestamp` - Časové razítko získání ceny
  - `PriceBtcEur` - Cena BTC v EUR
  - `ExchangeRateEurCzk` - Směnný kurz EUR/CZK
  - `PriceBtcCzk` - Cena BTC v CZK
  - `Note` - Poznámka (max 500 znaků)
  - `CreatedAt` - Datum vytvoření záznamu
- Vytvoří indexy pro optimalizaci dotazů

### 02_stored_procedures.sql
Vytvoří následující stored procedures:

1. **usp_InsertBitcoinPrice** - Vložení nové ceny
   ```sql
   EXEC usp_InsertBitcoinPrice
       @Timestamp = '2024-01-01 12:00:00',
       @PriceBtcEur = 85000.00,
       @ExchangeRateEurCzk = 25.15,
       @PriceBtcCzk = 2137750.00,
       @Note = 'Test',
       @NewId OUTPUT;
   ```

2. **usp_GetAllBitcoinPrices** - Získání všech cen
   ```sql
   EXEC usp_GetAllBitcoinPrices;
   ```

3. **usp_GetBitcoinPriceById** - Získání ceny podle ID
   ```sql
   EXEC usp_GetBitcoinPriceById @Id = 1;
   ```

4. **usp_UpdateBitcoinPriceNote** - Aktualizace poznámky
   ```sql
   EXEC usp_UpdateBitcoinPriceNote @Id = 1, @Note = 'Nová poznámka';
   ```

5. **usp_DeleteBitcoinPrices** - Smazání záznamů
   ```sql
   EXEC usp_DeleteBitcoinPrices @IdList = '1,2,3';
   ```

6. **usp_GetBitcoinPriceStatistics** - Získání statistik
   ```sql
   EXEC usp_GetBitcoinPriceStatistics;
   ```

### 03_sample_data.sql
- Vloží ukázková data pro testování (pouze pokud je tabulka prázdná)
- Obsahuje 8 záznamů za poslední týden

## Spuštění skriptů

### Automaticky (při použití Docker Compose)
Entity Framework automaticky vytvoří databázi a tabulky při startu aplikace.

### Manuálně (SQL Server Management Studio nebo Azure Data Studio)

1. Připojte se k SQL Server instanci
2. Spusťte skripty v pořadí:
   - `01_create_database.sql`
   - `02_stored_procedures.sql`
   - `03_sample_data.sql` (volitelné)

### Pomocí sqlcmd

```bash
sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Passw0rd' -i 01_create_database.sql
sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Passw0rd' -i 02_stored_procedures.sql
sqlcmd -S localhost,1433 -U sa -P 'YourStrong@Passw0rd' -i 03_sample_data.sql
```

## Poznámky

- Entity Framework Code First přístup vytváří migrační skripty automaticky
- Tyto T-SQL skripty jsou dodávány jako alternativa a pro lepší pochopení databázové struktury
- Stored procedures nejsou používány v aktuální implementaci API (používá se Entity Framework), ale jsou k dispozici pro případné budoucí použití nebo alternativní implementaci
