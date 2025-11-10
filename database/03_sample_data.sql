-- ============================================
-- Bitcoin Tracker - Ukázková data
-- ============================================

USE BitcoinTrackerDB;
GO

-- Vložení ukázkových dat (pouze pokud tabulka je prázdná)
IF NOT EXISTS (SELECT 1 FROM [dbo].[BitcoinPrices])
BEGIN
    PRINT 'Vkládám ukázková data...';

    INSERT INTO [dbo].[BitcoinPrices] ([Timestamp], [PriceBtcEur], [ExchangeRateEurCzk], [PriceBtcCzk], [Note], [CreatedAt])
    VALUES
        (DATEADD(DAY, -7, GETUTCDATE()), 85000.00, 25.1500, 2137750.00, 'Ukázkový záznam - před týdnem', DATEADD(DAY, -7, GETUTCDATE())),
        (DATEADD(DAY, -6, GETUTCDATE()), 86500.00, 25.1200, 2172880.00, 'Ukázkový záznam - před 6 dny', DATEADD(DAY, -6, GETUTCDATE())),
        (DATEADD(DAY, -5, GETUTCDATE()), 84200.00, 25.1800, 2120556.00, 'Ukázkový záznam - před 5 dny', DATEADD(DAY, -5, GETUTCDATE())),
        (DATEADD(DAY, -4, GETUTCDATE()), 87000.00, 25.1000, 2183700.00, 'Ukázkový záznam - před 4 dny', DATEADD(DAY, -4, GETUTCDATE())),
        (DATEADD(DAY, -3, GETUTCDATE()), 88500.00, 25.0800, 2219580.00, 'Ukázkový záznam - před 3 dny', DATEADD(DAY, -3, GETUTCDATE())),
        (DATEADD(DAY, -2, GETUTCDATE()), 87800.00, 25.1300, 2206414.00, 'Ukázkový záznam - před 2 dny', DATEADD(DAY, -2, GETUTCDATE())),
        (DATEADD(DAY, -1, GETUTCDATE()), 89000.00, 25.0900, 2233010.00, 'Ukázkový záznam - včera', DATEADD(DAY, -1, GETUTCDATE())),
        (GETUTCDATE(), 90000.00, 25.1100, 2259900.00, 'Ukázkový záznam - dnes', GETUTCDATE());

    PRINT 'Ukázková data byla úspěšně vložena.';
END
ELSE
BEGIN
    PRINT 'Tabulka již obsahuje data, ukázková data nebyla vložena.';
END
GO
