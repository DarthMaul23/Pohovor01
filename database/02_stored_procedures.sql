-- ============================================
-- Bitcoin Tracker - Stored Procedures
-- ============================================

USE BitcoinTrackerDB;
GO

-- ============================================
-- Procedura: Uložení nové ceny Bitcoinu
-- ============================================

IF OBJECT_ID('[dbo].[usp_InsertBitcoinPrice]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_InsertBitcoinPrice];
GO

CREATE PROCEDURE [dbo].[usp_InsertBitcoinPrice]
    @Timestamp DATETIME2(7),
    @PriceBtcEur DECIMAL(18,2),
    @ExchangeRateEurCzk DECIMAL(18,4),
    @PriceBtcCzk DECIMAL(18,2),
    @Note NVARCHAR(500),
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO [dbo].[BitcoinPrices]
        (
            [Timestamp],
            [PriceBtcEur],
            [ExchangeRateEurCzk],
            [PriceBtcCzk],
            [Note],
            [CreatedAt]
        )
        VALUES
        (
            @Timestamp,
            @PriceBtcEur,
            @ExchangeRateEurCzk,
            @PriceBtcCzk,
            @Note,
            GETUTCDATE()
        );

        SET @NewId = SCOPE_IDENTITY();

        RETURN 0; -- Úspěch
    END TRY
    BEGIN CATCH
        PRINT 'Chyba při vkládání záznamu: ' + ERROR_MESSAGE();
        RETURN -1; -- Chyba
    END CATCH
END
GO

-- ============================================
-- Procedura: Získání všech uložených cen
-- ============================================

IF OBJECT_ID('[dbo].[usp_GetAllBitcoinPrices]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetAllBitcoinPrices];
GO

CREATE PROCEDURE [dbo].[usp_GetAllBitcoinPrices]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [Timestamp],
        [PriceBtcEur],
        [ExchangeRateEurCzk],
        [PriceBtcCzk],
        [Note],
        [CreatedAt]
    FROM [dbo].[BitcoinPrices]
    ORDER BY [CreatedAt] DESC;
END
GO

-- ============================================
-- Procedura: Získání ceny podle ID
-- ============================================

IF OBJECT_ID('[dbo].[usp_GetBitcoinPriceById]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetBitcoinPriceById];
GO

CREATE PROCEDURE [dbo].[usp_GetBitcoinPriceById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        [Id],
        [Timestamp],
        [PriceBtcEur],
        [ExchangeRateEurCzk],
        [PriceBtcCzk],
        [Note],
        [CreatedAt]
    FROM [dbo].[BitcoinPrices]
    WHERE [Id] = @Id;
END
GO

-- ============================================
-- Procedura: Aktualizace poznámky
-- ============================================

IF OBJECT_ID('[dbo].[usp_UpdateBitcoinPriceNote]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_UpdateBitcoinPriceNote];
GO

CREATE PROCEDURE [dbo].[usp_UpdateBitcoinPriceNote]
    @Id INT,
    @Note NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE [dbo].[BitcoinPrices]
        SET [Note] = @Note
        WHERE [Id] = @Id;

        IF @@ROWCOUNT = 0
        BEGIN
            PRINT 'Záznam s ID ' + CAST(@Id AS NVARCHAR(10)) + ' nebyl nalezen.';
            RETURN -1;
        END

        RETURN 0; -- Úspěch
    END TRY
    BEGIN CATCH
        PRINT 'Chyba při aktualizaci poznámky: ' + ERROR_MESSAGE();
        RETURN -1; -- Chyba
    END CATCH
END
GO

-- ============================================
-- Procedura: Smazání záznamů podle ID
-- ============================================

IF OBJECT_ID('[dbo].[usp_DeleteBitcoinPrices]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_DeleteBitcoinPrices];
GO

CREATE PROCEDURE [dbo].[usp_DeleteBitcoinPrices]
    @IdList NVARCHAR(MAX) -- Čárkami oddělený seznam ID
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM [dbo].[BitcoinPrices]
        WHERE [Id] IN (SELECT value FROM STRING_SPLIT(@IdList, ','));

        DECLARE @DeletedCount INT = @@ROWCOUNT;
        PRINT 'Smazáno ' + CAST(@DeletedCount AS NVARCHAR(10)) + ' záznamů.';

        RETURN @DeletedCount;
    END TRY
    BEGIN CATCH
        PRINT 'Chyba při mazání záznamů: ' + ERROR_MESSAGE();
        RETURN -1; -- Chyba
    END CATCH
END
GO

-- ============================================
-- Procedura: Získání statistik
-- ============================================

IF OBJECT_ID('[dbo].[usp_GetBitcoinPriceStatistics]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetBitcoinPriceStatistics];
GO

CREATE PROCEDURE [dbo].[usp_GetBitcoinPriceStatistics]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(*) AS TotalRecords,
        MIN([PriceBtcCzk]) AS MinPrice,
        MAX([PriceBtcCzk]) AS MaxPrice,
        AVG([PriceBtcCzk]) AS AvgPrice,
        MIN([CreatedAt]) AS OldestRecord,
        MAX([CreatedAt]) AS NewestRecord
    FROM [dbo].[BitcoinPrices];
END
GO

PRINT 'Všechny stored procedures byly úspěšně vytvořeny.';
GO
