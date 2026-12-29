-- Run in the Mandi database after reviewing the schema and backing up the database.
-- These rights are separate from ISLDB_2627.dbo.OTH_ABNORMAL_RIGHTS.
CREATE TABLE dbo.MANDI_ABNORMAL_RIGHTS
(
    MAR_USER nvarchar(100) NOT NULL,
    MAR_REASON int NOT NULL,
    MAR_UPDATED_BY nvarchar(100) NOT NULL,
    MAR_UPDATED_AT datetime2(0) NOT NULL,
    CONSTRAINT PK_MANDI_ABNORMAL_RIGHTS PRIMARY KEY (MAR_USER, MAR_REASON),
    CONSTRAINT CK_MANDI_ABNORMAL_REASON CHECK (MAR_REASON IN (1, 2, 3))
);
GO
