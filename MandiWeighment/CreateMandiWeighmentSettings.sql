-- Run in the Mandi database after review. The FTP password is stored as plain
-- text as requested: restrict database, backup and network access accordingly.
CREATE TABLE dbo.MandiWeighmentSettings
(
    SettingsId tinyint NOT NULL CONSTRAINT PK_MandiWeighmentSettings PRIMARY KEY,
    FtpUrl nvarchar(2048) NOT NULL,
    FtpUser nvarchar(256) NOT NULL,
    FtpPassword nvarchar(256) NOT NULL,
    FtpUseTls bit NOT NULL,
    CONSTRAINT CK_MandiWeighmentSettings_SingleRow CHECK (SettingsId = 1)
);
GO
