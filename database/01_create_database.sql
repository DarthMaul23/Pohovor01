-- ============================================
-- Bitcoin Tracker - Vytvoření databáze
-- ============================================

-- Vytvoření databáze (pokud neexistuje)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'BitcoinTrackerDB')
BEGIN
    CREATE DATABASE BitcoinTrackerDB;
    PRINT 'Databáze BitcoinTrackerDB byla vytvořena.';
END
ELSE
BEGIN
    PRINT 'Databáze BitcoinTrackerDB již existuje.';
END
GO

USE BitcoinTrackerDB;
GO

-- ============================================
-- Vytvoření tabulky BitcoinPrices
-- ============================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[BitcoinPrices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[BitcoinPrices]
    (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Timestamp] DATETIME2(7) NOT NULL,
        [PriceBtcEur] DECIMAL(18,2) NOT NULL,
        [ExchangeRateEurCzk] DECIMAL(18,4) NOT NULL,
        [PriceBtcCzk] DECIMAL(18,2) NOT NULL,
        [Note] NVARCHAR(500) NOT NULL,
        [CreatedAt] DATETIME2(7) NOT NULL CONSTRAINT [DF_BitcoinPrices_CreatedAt] DEFAULT (GETUTCDATE()),

        CONSTRAINT [PK_BitcoinPrices] PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    -- Vytvoření indexů pro rychlejší vyhledávání
    CREATE NONCLUSTERED INDEX [IX_BitcoinPrices_Timestamp] ON [dbo].[BitcoinPrices]([Timestamp] ASC);
    CREATE NONCLUSTERED INDEX [IX_BitcoinPrices_CreatedAt] ON [dbo].[BitcoinPrices]([CreatedAt] ASC);

    PRINT 'Tabulka BitcoinPrices byla vytvořena.';
END
ELSE
BEGIN
    PRINT 'Tabulka BitcoinPrices již existuje.';
END
GO
