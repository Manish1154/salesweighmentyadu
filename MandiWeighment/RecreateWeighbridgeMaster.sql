-- DESTRUCTIVE: deletes ALL existing dbo.WeighbridgeMaster records and settings.
-- Run only in the intended Mandi database after taking and verifying a backup.
-- Re-enter all weighbridge settings after running this script.
-- The drop will fail if another table has a foreign key to WeighbridgeMaster.
-- Cameras I, II and III are front, top and back respectively.
-- K_CAMERA_MODE: 0 = none, 1 = front, 2 = back, 3 = front+back,
-- 4 = top, 5 = all, 6 = front+top, 7 = top+back.
-- Value 3 is the legacy front-and-back mode and is not offered for new settings.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.WeighbridgeMaster', N'U') IS NOT NULL
        DROP TABLE dbo.WeighbridgeMaster;

    CREATE TABLE dbo.WeighbridgeMaster
    (
        K_ID numeric(2, 0) NOT NULL PRIMARY KEY,
        K_KANTA_NAME varchar(50) NULL,
        K_STATUS numeric(1, 0) NULL,
        K_IP varchar(50) NULL,
        K_COMPUTERID varchar(50) NULL,
        K_CAMERAI_IP varchar(100) NULL,
        K_CAMERAI_USER varchar(100) NULL,
        K_CAMERAI_PASS varchar(100) NULL,
        K_CAMERAII_IP varchar(100) NULL,
        K_CAMERAII_USER varchar(100) NULL,
        K_CAMERAII_PASS varchar(100) NULL,
        K_CAMERAIII_IP varchar(100) NULL,
        K_CAMERAIII_USER varchar(100) NULL,
        K_CAMERAIII_PASS varchar(100) NULL,
        K_CAMERA_MODE numeric(1, 0) NULL DEFAULT (0),
        K_CAMERAI_IS_ANPR bit NOT NULL DEFAULT (0),
        K_CAMERAII_IS_ANPR bit NOT NULL DEFAULT (0),
        K_CAMERAIII_IS_ANPR bit NOT NULL DEFAULT (0),
        K_ANPR_FIRST varchar(100) NULL,
        K_ANPR_SECOND varchar(100) NULL,
        K_ANPR_THIRD varchar(100) NULL,
        K_AI numeric(1, 0) NOT NULL DEFAULT (0),
        K_AI_API_URL varchar(500) NULL,
        K_WEIGHTPORTNAME varchar(10) NULL DEFAULT (' '),
        K_BUTTONPORTNAME varchar(10) NULL DEFAULT (' '),
        K_LPTPORT varchar(10) NULL DEFAULT (' '),
        K_ALLOW_GROSS bit NOT NULL DEFAULT (0),
        K_ALLOW_TARE bit NOT NULL DEFAULT (0),
        K_BAUDRATE numeric(6, 0) NOT NULL DEFAULT (0),
        K_DIGITIZERTYPE numeric(3, 0) NOT NULL DEFAULT (0),
        K_SPLVILL numeric(1, 0) NOT NULL DEFAULT (0),
        K_VOICE numeric(1, 0) NOT NULL DEFAULT (0),
        K_DIGITIZER_OFFLINE numeric(1, 0) NOT NULL DEFAULT (0),
        K_XP numeric(1, 0) NOT NULL DEFAULT (0),
        K_PROCEEDBTN numeric(1, 0) NOT NULL DEFAULT (0),
        K_LAST_VARITY_SLIP numeric(7, 0) NOT NULL DEFAULT (0),
        K_GRAPHICS_PRINT numeric(1, 0) NOT NULL DEFAULT (0),
        K_UHFIIP varchar(50) NOT NULL DEFAULT (''),
        K_UHFIIIP varchar(50) NOT NULL DEFAULT (''),
        K_CONTROLLERIP varchar(50) NOT NULL DEFAULT (''),
        K_UHFIPORT int NOT NULL DEFAULT (0),
        K_UHFIIIPORT int NOT NULL DEFAULT (0),
        K_CONTROLLERPORT int NOT NULL DEFAULT (0),
        K_ALLOW_KG int NOT NULL DEFAULT (0)
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
