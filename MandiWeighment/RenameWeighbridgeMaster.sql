-- Review and run only in the separate Mandi database before deploying the
-- updated application. Back up the database and review other applications,
-- views, procedures, triggers, and scripts that reference dbo.KANTA first.
-- Renaming does not update references in SQL module definitions.
-- Existing rows, columns, indexes, constraints, permissions, and foreign keys
-- remain in place; column and constraint names are not renamed.

IF OBJECT_ID(N'dbo.KANTA', N'U') IS NULL
    THROW 50000, 'Table dbo.KANTA does not exist or is not accessible.', 1;

IF OBJECT_ID(N'dbo.WeighbridgeMaster') IS NOT NULL
    THROW 50000, 'An object named dbo.WeighbridgeMaster already exists.', 1;

EXEC sys.sp_rename N'dbo.KANTA', N'WeighbridgeMaster', N'OBJECT';
GO
