USE [ISLDB_2627]
GO

-- Copies the source columns and defaults. OTH_NO is bigint to accommodate the 99 suffix.
-- Run once, after confirming the database. Existing backup data is never replaced.
-- For non-su users, register these menu names in Action Menu and grant access in Action User:
-- otherWeighmentBackupToolStripMenuItem
-- otherWeighmentBackupReportToolStripMenuItem
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.VIB_OTHER_CANE', N'U') IS NULL
        THROW 50000, 'Source table dbo.VIB_OTHER_CANE does not exist.', 1;
    IF OBJECT_ID(N'dbo.VIB_OTHER_CANE_BACKUP', N'U') IS NOT NULL
        THROW 50001, 'Backup table already exists; no changes were made.', 1;

    SELECT TOP (0) *
    INTO dbo.VIB_OTHER_CANE_BACKUP
    FROM dbo.VIB_OTHER_CANE;

    ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP ALTER COLUMN OTH_NO bigint NOT NULL;
    ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP
        ADD OTH_MOVED_BY nvarchar(128) NULL, OTH_MOVED_DATE datetime2(0) NULL;
    ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP
        ADD CONSTRAINT PK_VIB_OTHER_CANE_BACKUP PRIMARY KEY CLUSTERED (OTH_NO);

    DECLARE @column sysname, @definition nvarchar(max), @sql nvarchar(max);
    DECLARE source_defaults CURSOR LOCAL FAST_FORWARD FOR
        SELECT c.name, d.definition
        FROM sys.default_constraints AS d
        JOIN sys.columns AS c ON c.object_id = d.parent_object_id AND c.column_id = d.parent_column_id
        WHERE d.parent_object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE');

    OPEN source_defaults;
    FETCH NEXT FROM source_defaults INTO @column, @definition;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE dbo.VIB_OTHER_CANE_BACKUP ADD DEFAULT ' + @definition
            + N' FOR ' + QUOTENAME(@column) + N';';
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM source_defaults INTO @column, @definition;
    END;
    CLOSE source_defaults;
    DEALLOCATE source_defaults;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
