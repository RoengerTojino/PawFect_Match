USE DB_PawfectMatch;
GO

CREATE OR ALTER PROCEDURE sp_ApproveAdoption
    @ApplicationID INT,
    @AdminUserID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @AnimalID INT;

        SELECT @AnimalID = AnimalID
        FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
        WHERE ApplicationID = @ApplicationID
          AND Status IN ('Submitted', 'UnderReview');

        IF @AnimalID IS NULL
            THROW 50001, 'Application not found or not eligible for approval.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM tbl_Users
            WHERE UserID = @AdminUserID
              AND Role = 'Admin'
              AND IsActive = 1
        )
            THROW 50002, 'Invalid or inactive administrator.', 1;

        IF NOT EXISTS (
            SELECT 1
            FROM tbl_Animals WITH (UPDLOCK, HOLDLOCK)
            WHERE AnimalID = @AnimalID
              AND Status = 'Available'
        )
            THROW 50003, 'Animal is not available for adoption.', 1;

        UPDATE tbl_Applications
        SET Status = 'Approved',
            ReviewedBy = @AdminUserID,
            ReviewedAt = SYSDATETIME(),
            ReviewNotes = 'Approved through adoption transaction.'
        WHERE ApplicationID = @ApplicationID;

        UPDATE tbl_Animals
        SET Status = 'Adopted'
        WHERE AnimalID = @AnimalID;

        INSERT INTO tbl_AdoptionHistory
            (ApplicationID, AdoptionDate, Notes)
        VALUES
            (@ApplicationID, CONVERT(date, GETDATE()),
             'Adoption completed successfully.');

        COMMIT TRANSACTION;

        SELECT 'Adoption completed successfully.' AS Result;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO