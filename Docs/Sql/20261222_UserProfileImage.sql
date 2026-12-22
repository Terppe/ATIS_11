-- Stop ATIS and back up the database (including FILESTREAM data) before running.
-- Run in the ATIS database before starting the updated application.
-- Existing profile image bytes are verified before the old columns are cleared.
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Tbl81Images', N'U') IS NULL
        OR OBJECT_ID(N'dbo.TblUserProfiles', N'U') IS NULL
        THROW 51000, 'Select the ATIS database before running this migration.', 1;

    DECLARE @lockedRows bigint;
    SELECT @lockedRows = COUNT_BIG(*) FROM dbo.TblUserProfiles WITH (TABLOCKX, HOLDLOCK);
    SELECT @lockedRows = COUNT_BIG(*) FROM dbo.Tbl81Images WITH (TABLOCKX, HOLDLOCK);

    IF COL_LENGTH(N'dbo.Tbl81Images', N'UserProfileID') IS NULL
        ALTER TABLE dbo.Tbl81Images ADD UserProfileID int NULL;

    -- Compile references to the new column only after ALTER TABLE has completed.
    EXEC sys.sp_executesql N'
        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE object_id = OBJECT_ID(N''dbo.Tbl81Images'')
              AND name = N''UX_Tbl81Images_UserProfileID''
        )
            CREATE UNIQUE INDEX UX_Tbl81Images_UserProfileID
                ON dbo.Tbl81Images(UserProfileID) WHERE UserProfileID IS NOT NULL;

        IF OBJECT_ID(N''dbo.FK_Tbl81Images_UserProfiles'', N''F'') IS NULL
            ALTER TABLE dbo.Tbl81Images WITH CHECK
                ADD CONSTRAINT FK_Tbl81Images_UserProfiles
                FOREIGN KEY (UserProfileID) REFERENCES dbo.TblUserProfiles(UserProfileID)
                ON DELETE CASCADE;

        IF OBJECT_ID(N''dbo.CK_Tbl81Images_UserProfileAssociation'', N''C'') IS NULL
            ALTER TABLE dbo.Tbl81Images WITH CHECK
                ADD CONSTRAINT CK_Tbl81Images_UserProfileAssociation CHECK (
                    UserProfileID IS NULL OR (
                        UserProfileID > 0
                        AND ISNULL(SpeciesID, 0) = 0
                        AND ISNULL(FoodID, 0) = 0
                        AND ISNULL(DiseaseID, 0) = 0
                        AND ISNULL(MiscellaneousID, 0) = 0
                    )
                );

        DECLARE @maxCountID bigint = (
            SELECT ISNULL(MAX(CONVERT(bigint, CountID)), 0) FROM dbo.Tbl81Images
        );
        DECLARE @newImages bigint = (
            SELECT COUNT_BIG(*)
            FROM dbo.TblUserProfiles p
            WHERE DATALENGTH(p.Filestream) > 0
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.Tbl81Images i WHERE i.UserProfileID = p.UserProfileID
              )
        );
        IF @maxCountID + @newImages > 2147483647
            THROW 51001, ''No CountID range remains for the migrated profile images.'', 1;

        INSERT INTO dbo.Tbl81Images (
            UserProfileID, CountID, Info,
            Writer, WriterDate, Updater, UpdaterDate,
            Filestream, ImageMimeType, FilestreamID
        )
        SELECT
            p.UserProfileID,
            @maxCountID + ROW_NUMBER() OVER (ORDER BY p.UserProfileID),
            LEFT(CONCAT(N''Profile image: '', p.Email), 100),
            p.Writer, p.WriterDate, p.Updater, p.UpdaterDate,
            p.Filestream, p.ImageMimeType, NEWID()
        FROM dbo.TblUserProfiles p
        WHERE DATALENGTH(p.Filestream) > 0
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Tbl81Images i WHERE i.UserProfileID = p.UserProfileID
          );

        IF EXISTS (
            SELECT 1
            FROM dbo.TblUserProfiles p
            WHERE DATALENGTH(p.Filestream) > 0
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.Tbl81Images i
                  WHERE i.UserProfileID = p.UserProfileID
                    AND DATALENGTH(i.Filestream) = DATALENGTH(p.Filestream)
                    AND i.Filestream = p.Filestream
                    AND ISNULL(i.ImageMimeType, N'''') = ISNULL(p.ImageMimeType, N'''')
              )
        )
            THROW 51002, ''Profile image verification failed. No changes were committed.'', 1;

        UPDATE dbo.TblUserProfiles
        SET Filestream = NULL, ImageMimeType = NULL, FilestreamID = NULL
        WHERE Filestream IS NOT NULL OR ImageMimeType IS NOT NULL OR FilestreamID IS NOT NULL;
    ';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

EXEC sys.sp_executesql N'
    SELECT COUNT_BIG(*) AS ProfileImageCount
    FROM dbo.Tbl81Images
    WHERE UserProfileID IS NOT NULL;
';
