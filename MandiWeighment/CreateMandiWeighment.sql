-- Run in the separate Mandi database after reviewing its existing schema.
-- Mandi uses its own login state, audit, machine and digitizer helpers; it still
-- requires the sql_san UI library. Build into a fresh output folder for deployment
-- so files left over from older builds are not included.
-- RecreateWeighbridgeMaster.sql DROPS the existing table and all its data.
-- Back up first and re-enter every weighbridge setting after running it.
-- Enable Gross and/or Tare explicitly for each weighbridge; both default to off.
-- Cameras I, II and III are front, top and back. Camera mode is 0 = none,
-- 1 = front, 2 = back, 3 = front+back, 4 = top, 5 = all,
-- 6 = front+top, 7 = top+back.
-- Only selected cameras marked Is ANPR are used for ANPR; each needs a device ID.
-- If none are selected, ANPR is unavailable and validation is skipped.
-- ANPR_Passages must contain ID, DeviceID and VehicleNumber.
-- The ANPR check uses the latest ID, not a timestamp; old readings can match.
-- Put the selected weighbridge K_ID in vib.txt beside MandiWeighment.exe.
-- Weighbridge Master retains the kantaMasterToolStripMenuItem permission name.
-- Grant non-SU operators the ActionMenu entry named mandiWeighmentToolStripMenuItem.
-- Set K_ANPR_FIRST / K_ANPR_SECOND / K_ANPR_THIRD to enabled camera device IDs.
-- Gate entry number is optional and entered manually on the first weighment;
-- it is retained for the second weighment and printed on the slip.
-- No gate entry number is generated. Abnormal document numbers are derived as
-- 9000000000000 + MW_ID; the range 9000000000001-9999999999999 is Mandi-only.
-- Run WidenOtherAbnormalTruck.sql separately only after reviewing the shared database.
-- Run CreateMandiAbnormalRights.sql in the Mandi database. It keeps Mandi rights
-- separate from Other Weighment. Only SU can manage Mandi abnormal rights;
-- every approver, including SU, needs the appropriate reason right.
-- Review CreateMandiAbnormalReason.sql in ISLDB_2627 before enabling ANPR
-- mismatch approval; the script requires reason codes 1, 2 and 3 to be unused.
-- Grant non-SU approvers the ActionMenu entry named
-- mandiAbnormalApprovalToolStripMenuItem in addition to the reason right.
-- The SQL login needs access to ISLDB_2627 abnormal tables and employee master.
-- Approval is limited to reserved document numbers with a matching Mandi
-- weighment and vehicle; it never updates VIB_OTHER_CANE.
-- AI inference and AI request creation are not implemented. When K_AI is enabled
-- and a selected camera is not ANPR, saving is blocked rather than bypassing AI.
-- ANPR displays the latest reading and auto-loads IDs seen after startup.
-- For a second weighment, the latest reading is compared to the saved vehicle;
-- a mismatch creates reason 3 and blocks the save until approval.
-- A changed mismatch reading cannot reuse an earlier approval.
-- Both weighments write ASCII to PRINT.VIB beside the application executable and
-- invoke the matching PRINT_LPT1.bat through PRINT_LPT9.bat for K_LPTPORT.
-- Deploy those batch files beside the executable and keep them protected from
-- modification by untrusted users. The application requires write access there;
-- the most recent PRINT.VIB and PRINT.LOCK are retained.
-- The sample MandiWeighment.purformat must be deployed beside the executable.
-- Tool > Print Setting edits the active design for the current Windows user in
-- %LOCALAPPDATA%\MandiWeighment\MandiWeighment.purformat. The shipped sample
-- is used when no user design exists. Change the sample heading as needed.
-- A saved custom design with the old "GATE NO.-" / WEIGHBRIDGE_NO header is
-- mapped to GATE_ENTRY_NO at print time. Other custom designs must include
-- GATE_ENTRY_NO using Tool > Print Setting when a gate entry number is present.
-- Grant non-SU design editors the ActionMenu entry printSettingToolStripMenuItem.
-- Print previews show the same character layout sent through the batch file.
-- Run CreateMandiWeighmentSettings.sql separately. Grant non-SU settings editors
-- the ActionMenu entry mandiSettingsToolStripMenuItem only if they may see and
-- change the shared FTP password.
-- The FTP password is stored unencrypted in SQL; restrict access and protect backups.
-- FTP can use explicit FTPS; plain FTP transmits passwords and images unencrypted.
-- Selected camera snapshots are queued under the current Windows user's
-- %LOCALAPPDATA%\MandiWeighment\FtpQueue and retried while the application runs.
-- Queue files remain on that computer/user until uploaded. Monitor FTP status.
-- Captured image filenames are recorded in the gross/tare camera columns before
-- upload; a filename can therefore refer to an image still awaiting FTP upload.
-- Each UPLOADED_AT column records UTC time only after FTP confirms that image.
-- For an existing table, review and run AddMandiWeighmentImageColumns.sql and
-- AddMandiImageUploadStatus.sql before deploying the updated application.
-- Previously uploaded images and legacy files in the queue root are not
-- backfilled; older entries in database-pending are still processed.
-- New captures awaiting database updates remain in a server/database-specific
-- subfolder; changing the database configuration does not reassign them.
-- Startup checks and FTP retries run in the background. Menus are enabled only
-- after initialization and login session creation succeed.
-- Images are named wb_<counter>_<MW_ID>_<camera>_<gr|tr>[_npr]_<UTC timestamp>.jpg.
-- The timestamp format is yyyyMMddHHmmssfff. WB is the weighbridge K_ID.
-- Camera capture failures are reported after saving and cannot be recovered later.
-- LPT access and physical paper alignment must be tested on the target machine.
-- Register an unused AM_CODE in ActionMenu, then assign that code to each
-- operator in ActionUser; do not reuse an existing menu's AM_CODE.
-- Parameter Setting uses WEIGHT_PARAM and WEIGHT_PARAM_LOG. Grant non-SU
-- operators the ActionMenu entry named parameterSettingToolStripMenuItem.
-- Only SU can edit parameters; other authorized users have read-only access.
-- Configure exactly one WEIGHT_PARAM row with CON_ID = 1 and CON_VALUE = 1..10
-- for factory code before startup. ID 1 replaces the old factory mapping at 513;
-- it is not automatically migrated or copied from the old parameter values.
-- DigitizerDevelopmentMode reads weight.txt and still saves real transactions
-- to the configured database; use a separate test database for simulated weights.
-- The first gross or tare save after application startup requires a positive
-- stable weight (existing approximately 3-second wait), even if already loaded.
-- After every successful weighment, exactly zero must be observed before the
-- next stable weight can be saved. The gate persists if the form is reopened,
-- but resets when the application restarts. Save is manual.
-- After zero is observed and capture/printing finishes, the form clears for the
-- next weighment. Print remains available to reprint the last saved slip.

CREATE TABLE dbo.MANDI_WEIGHMENT
(
    MW_ID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_MANDI_WEIGHMENT PRIMARY KEY,
    MW_VEHICLE_NO nvarchar(50) NOT NULL,
    MW_VEHICLE_TYPE nvarchar(100) NOT NULL,
    MW_CUSTOMER nvarchar(200) NOT NULL,
    MW_MATERIAL nvarchar(200) NOT NULL,
    MW_RECEIVER nvarchar(200) NOT NULL,
    MW_GATE_ENTRY_NO nvarchar(100) NOT NULL, -- Optional manual entry; empty when not provided.
    MW_GROSS decimal(12,2) NULL,
    MW_GROSS_DATE datetime2(0) NULL,
    MW_GROSS_BY nvarchar(100) NULL,
    MW_GROSS_KANTA int NULL,
    MW_GROSS_ANPR_ID nvarchar(100) NULL,
    MW_GROSS_ANPR_DEVICE nvarchar(100) NULL,
    MW_GROSS_FRONT_IMAGE nvarchar(255) NULL,
    MW_GROSS_TOP_IMAGE nvarchar(255) NULL,
    MW_GROSS_BACK_IMAGE nvarchar(255) NULL,
    MW_GROSS_FRONT_UPLOADED_AT datetime2(3) NULL,
    MW_GROSS_TOP_UPLOADED_AT datetime2(3) NULL,
    MW_GROSS_BACK_UPLOADED_AT datetime2(3) NULL,
    MW_TARE decimal(12,2) NULL,
    MW_TARE_DATE datetime2(0) NULL,
    MW_TARE_BY nvarchar(100) NULL,
    MW_TARE_KANTA int NULL,
    MW_TARE_ANPR_ID nvarchar(100) NULL,
    MW_TARE_ANPR_DEVICE nvarchar(100) NULL,
    MW_TARE_FRONT_IMAGE nvarchar(255) NULL,
    MW_TARE_TOP_IMAGE nvarchar(255) NULL,
    MW_TARE_BACK_IMAGE nvarchar(255) NULL,
    MW_TARE_FRONT_UPLOADED_AT datetime2(3) NULL,
    MW_TARE_TOP_UPLOADED_AT datetime2(3) NULL,
    MW_TARE_BACK_UPLOADED_AT datetime2(3) NULL,
    MW_COMPLETE bit NOT NULL,
    CONSTRAINT CK_MANDI_WEIGHMENT_GROSS CHECK (MW_GROSS IS NULL OR MW_GROSS > 0),
    CONSTRAINT CK_MANDI_WEIGHMENT_TARE CHECK (MW_TARE IS NULL OR MW_TARE > 0),
    CONSTRAINT CK_MANDI_WEIGHMENT_ORDER CHECK (MW_GROSS IS NULL OR MW_TARE IS NULL OR MW_GROSS >= MW_TARE),
    CONSTRAINT CK_MANDI_WEIGHMENT_STATUS CHECK
    (
        (MW_COMPLETE = 0 AND ((MW_GROSS IS NULL AND MW_TARE IS NOT NULL) OR (MW_GROSS IS NOT NULL AND MW_TARE IS NULL)))
        OR (MW_COMPLETE = 1 AND MW_GROSS IS NOT NULL AND MW_TARE IS NOT NULL)
    )
);
GO
