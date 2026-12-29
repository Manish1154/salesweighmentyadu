-- Run only against the fresh abnormal-reason table dedicated to Mandi.
USE [ISLDB_2627];
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM dbo.OTH_ABNORMAL_REASON WHERE ABR_CODE IN (1, 2, 3))
        THROW 50000, 'A Mandi reason code already exists. No changes were made.', 1;

    INSERT INTO dbo.OTH_ABNORMAL_REASON (ABR_CODE, ABR_REASON, ABR_DISAPPROVE)
    VALUES (1, 'AI unsafe - gross weighment', 1),
           (2, 'AI unsafe - tare weighment', 1),
           (3, 'ANPR vehicle mismatch on second weighment', 1);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
