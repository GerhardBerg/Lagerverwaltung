-- In SQL Server Management Studio ausführen, nachdem die Datenbank gesichert wurde.
-- Ergänzt die vorhandenen Tabellen; bestehende Daten bleiben unverändert.
-- Die neuen Spalten erlauben NULL, damit bisherige Artikel und INSERTs weiter funktionieren.
USE [Lagerverwaltung];
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Test_Lager', N'U') IS NULL
       AND OBJECT_ID(N'dbo.Prod_Lager', N'U') IS NULL
        THROW 50001, N'Keine der erwarteten Lagertabellen unter dbo gefunden.', 1;

    IF OBJECT_ID(N'dbo.Test_Lager', N'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH(N'dbo.Test_Lager', N'Foto') IS NULL
            ALTER TABLE dbo.Test_Lager ADD Foto VARBINARY(MAX) NULL;
        IF COL_LENGTH(N'dbo.Test_Lager', N'DatenblattLink') IS NULL
            ALTER TABLE dbo.Test_Lager ADD DatenblattLink NVARCHAR(2048) NULL;
        IF COL_LENGTH(N'dbo.Test_Lager', N'BestellLink') IS NULL
            ALTER TABLE dbo.Test_Lager ADD BestellLink NVARCHAR(2048) NULL;
    END
    ELSE PRINT N'Hinweis: dbo.Test_Lager nicht vorhanden; übersprungen.';

    IF OBJECT_ID(N'dbo.Prod_Lager', N'U') IS NOT NULL
    BEGIN
        IF COL_LENGTH(N'dbo.Prod_Lager', N'Foto') IS NULL
            ALTER TABLE dbo.Prod_Lager ADD Foto VARBINARY(MAX) NULL;
        IF COL_LENGTH(N'dbo.Prod_Lager', N'DatenblattLink') IS NULL
            ALTER TABLE dbo.Prod_Lager ADD DatenblattLink NVARCHAR(2048) NULL;
        IF COL_LENGTH(N'dbo.Prod_Lager', N'BestellLink') IS NULL
            ALTER TABLE dbo.Prod_Lager ADD BestellLink NVARCHAR(2048) NULL;
    END
    ELSE PRINT N'Hinweis: dbo.Prod_Lager nicht vorhanden; übersprungen.';

    -- Vorhandene gleichnamige Spalten auf passende Datentypen prüfen.
    IF EXISTS (
        SELECT 1
        FROM sys.columns c
        JOIN sys.tables t ON c.object_id = t.object_id
        JOIN sys.schemas s ON t.schema_id = s.schema_id
        WHERE s.name = N'dbo' AND t.name IN (N'Test_Lager', N'Prod_Lager')
          AND ((c.name = N'Foto' AND (TYPE_NAME(c.system_type_id) <> N'varbinary' OR c.max_length <> -1 OR c.is_nullable = 0))
            OR (c.name IN (N'DatenblattLink', N'BestellLink') AND
                (TYPE_NAME(c.system_type_id) <> N'nvarchar' OR (c.max_length <> -1 AND c.max_length < 4096) OR c.is_nullable = 0)))
    )
        THROW 50002, N'Vorhandene Foto- oder Linkspalten haben einen unerwarteten Datentyp. Bitte prüfen.', 1;

    COMMIT TRANSACTION;
    PRINT N'Lagererweiterung abgeschlossen.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
SELECT s.name AS [Schema], t.name AS Tabelle, c.name AS Spalte,
       TYPE_NAME(c.system_type_id) AS Datentyp, c.max_length AS MaxBytes, c.is_nullable AS ErlaubtNull
FROM sys.columns c
JOIN sys.tables t ON c.object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE s.name = N'dbo' AND t.name IN (N'Test_Lager', N'Prod_Lager')
  AND c.name IN (N'Foto', N'DatenblattLink', N'BestellLink')
ORDER BY t.name, c.column_id;
