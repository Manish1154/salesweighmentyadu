-- Run only after reviewing and backing up the shared Other Weighment database.
-- The existing approval table must accept Mandi vehicle numbers up to 50 characters.
USE [ISLDB_2627];
GO
ALTER TABLE dbo.OTH_ABNORMAL_WMNT ALTER COLUMN AW_TRUCK varchar(50) NOT NULL;
GO
