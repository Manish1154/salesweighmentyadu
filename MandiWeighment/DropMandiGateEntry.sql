-- Destructive: permanently removes all Mandi gate-entry reservations.
-- Back up any data that must be retained before running this script.
USE [MandiWeighment];
GO

IF OBJECT_ID(N'dbo.MANDI_GATE_ENTRY', N'U') IS NOT NULL
    DROP TABLE dbo.MANDI_GATE_ENTRY;
GO
