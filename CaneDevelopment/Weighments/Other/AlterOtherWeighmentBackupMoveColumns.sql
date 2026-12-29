USE [ISLDB_2627]
GO

-- Existing backup rows retain NULL for the unknown mover and move date.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.VIB_OTHER_CANE_BACKUP', N'U') IS NULL
        THROW 50000, 'Backup table does not exist. Run CreateOtherWeighmentBackup.sql instead.', 1;

    IF COL_LENGTH(N'dbo.VIB_OTHER_CANE_BACKUP', N'OTH_MOVED_BY') IS NULL
        ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP ADD OTH_MOVED_BY nvarchar(128) NULL;
    IF COL_LENGTH(N'dbo.VIB_OTHER_CANE_BACKUP', N'OTH_MOVED_DATE') IS NULL
        ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP ADD OTH_MOVED_DATE datetime2(0) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE_BACKUP') AND name = N'OTH_MOVED_BY'
          AND system_type_id = 231 AND (max_length >= 256 OR max_length = -1) AND is_computed = 0)
        THROW 50001, 'Existing OTH_MOVED_BY column is not compatible with nvarchar(128).', 1;
    IF NOT EXISTS (SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE_BACKUP') AND name = N'OTH_MOVED_DATE'
          AND system_type_id = 42 AND is_computed = 0)
        THROW 50002, 'Existing OTH_MOVED_DATE column is not compatible with datetime2.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
