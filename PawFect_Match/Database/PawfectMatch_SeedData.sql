
USE DB_PawfectMatch;
GO

SET NOCOUNT ON;

-- =============================================
-- 1. SAMPLE USERS
-- Uses the same PBKDF2 format as AuthenticationService.
-- Existing seeded accounts will have their hashes updated.
-- =============================================

DECLARE @AdminPasswordHash NVARCHAR(500) =
    N'PASTE_YOUR_ADMIN_HASH_HERE';

DECLARE @AdopterPasswordHash NVARCHAR(500) =
    N'PASTE_YOUR_ADOPTER_HASH_HERE';

IF @AdminPasswordHash NOT LIKE N'PBKDF2$SHA256$%'
   OR @AdopterPasswordHash NOT LIKE N'PBKDF2$SHA256$%'
BEGIN
    THROW 50001,
        'Replace both password hash placeholders with generated PBKDF2 hashes.',
        1;
END;

-- Admin account: update if it already exists, otherwise insert.
IF EXISTS (
    SELECT 1 FROM dbo.tbl_Users
    WHERE Username = 'admin_seed'
)
BEGIN
    UPDATE dbo.tbl_Users
    SET PasswordHash = @AdminPasswordHash
    WHERE Username = 'admin_seed';
END
ELSE
BEGIN
    INSERT INTO dbo.tbl_Users
        (Username, Email, PasswordHash, Role)
    VALUES
        ('admin_seed', 'admin_seed@example.com',
         @AdminPasswordHash, 'Admin');
END;

-- Adopter account: update if it already exists, otherwise insert.
IF EXISTS (
    SELECT 1 FROM dbo.tbl_Users
    WHERE Username = 'adopter_seed'
)
BEGIN
    UPDATE dbo.tbl_Users
    SET PasswordHash = @AdopterPasswordHash
    WHERE Username = 'adopter_seed';
END
ELSE
BEGIN
    INSERT INTO dbo.tbl_Users
        (Username, Email, PasswordHash, Role)
    VALUES
        ('adopter_seed', 'adopter_seed@example.com',
         @AdopterPasswordHash, 'Adopter');
END;

-- =============================================
-- 2. SAMPLE ADOPTER
-- =============================================

INSERT INTO dbo.tbl_Adopters
    (UserID, FullName, Phone, Address, PreferredAnimal,
     PreferredSize, HomeType, HasYard, HasFencedYard,
     ActivityLevel, HasOtherPets, HasChildren, ExperienceLevel)
SELECT
    u.UserID,
    'Juan Dela Cruz',
    '09123456789',
    'Valenzuela City',
    'No preference',
    'No preference',
    'House',
    1,
    0,
    'Moderate',
    0,
    0,
    'Beginner'
FROM dbo.tbl_Users AS u
WHERE u.Username = 'adopter_seed'
AND NOT EXISTS (
    SELECT 1
    FROM dbo.tbl_Adopters AS ad
    WHERE ad.UserID = u.UserID
);

-- =============================================
-- 3. SAMPLE ANIMALS
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.tbl_Animals
    WHERE Name = 'Buddy' AND Species = 'Dog'
)
BEGIN
    INSERT INTO dbo.tbl_Animals
        (Name, Species, Breed, Age, Gender, Size,
         ActivityLevel, Description, Status)
    VALUES
        ('Buddy', 'Dog', 'Golden Retriever', 3, 'Male',
         'Large', 'High',
         'Friendly and playful dog.', 'Available');
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.tbl_Animals
    WHERE Name = 'Luna' AND Species = 'Cat'
)
BEGIN
    INSERT INTO dbo.tbl_Animals
        (Name, Species, Breed, Age, Gender, Size,
         ActivityLevel, Description, Status)
    VALUES
        ('Luna', 'Cat', 'Persian', 2, 'Female',
         'Small', 'Low',
         'Calm and affectionate cat.', 'Available');
END;

-- =============================================
-- 4. DOG DETAILS
-- =============================================

INSERT INTO dbo.tbl_Dogs (AnimalID, TrainingStatus)
SELECT AnimalID, 'Basic Training'
FROM dbo.tbl_Animals AS a
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_Dogs AS d
    WHERE d.AnimalID = a.AnimalID
);

-- =============================================
-- 5. CAT DETAILS
-- =============================================

INSERT INTO dbo.tbl_Cats (AnimalID, Temperament, IndoorPreference)
SELECT AnimalID, 'Gentle', 1
FROM dbo.tbl_Animals AS a
WHERE a.Name = 'Luna'
AND a.Species = 'Cat'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_Cats AS c
    WHERE c.AnimalID = a.AnimalID
);

-- =============================================
-- 6. SAMPLE ANIMAL REQUIREMENTS
-- =============================================

INSERT INTO dbo.tbl_AnimalRequirements
    (AnimalID, RequiresFencedYard, GoodWithChildren,
     GoodWithOtherPets, MinimumExperience,
     RequirementNotes, RequirementsVerified)
SELECT
    AnimalID, 0, 1, 1, 'Beginner',
    'Friendly with children and other household pets.',
    1
FROM dbo.tbl_Animals AS a
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_AnimalRequirements AS r
    WHERE r.AnimalID = a.AnimalID
);

INSERT INTO dbo.tbl_AnimalRequirements
    (AnimalID, RequiresFencedYard, GoodWithChildren,
     GoodWithOtherPets, MinimumExperience,
     RequirementNotes, RequirementsVerified)
SELECT
    AnimalID, 0, 1, 0, 'Beginner',
    'Best suited for a calm indoor home.',
    1
FROM dbo.tbl_Animals AS a
WHERE a.Name = 'Luna'
AND a.Species = 'Cat'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_AnimalRequirements AS r
    WHERE r.AnimalID = a.AnimalID
);

-- =============================================
-- 7. SAMPLE MEDICAL RECORDS
-- =============================================

INSERT INTO dbo.tbl_MedicalRecords
    (AnimalID, RecordType, Description, RecordDate,
     NextDueDate, CreatedBy)
SELECT
    a.AnimalID,
    'Vaccination',
    'Sample vaccination record for testing.',
    '2026-11-20',
    '2027-11-20',
    u.UserID
FROM dbo.tbl_Animals AS a
CROSS JOIN dbo.tbl_Users AS u
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND u.Username = 'admin_seed'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_MedicalRecords AS m
    WHERE m.AnimalID = a.AnimalID
    AND m.RecordType = 'Vaccination'
    AND m.RecordDate = '2026-11-20'
);

INSERT INTO dbo.tbl_MedicalRecords
    (AnimalID, RecordType, Description, RecordDate,
     NextDueDate, CreatedBy)
SELECT
    a.AnimalID,
    'Checkup',
    'Sample general health checkup record for testing.',
    '2026-11-21',
    NULL,
    u.UserID
FROM dbo.tbl_Animals AS a
CROSS JOIN dbo.tbl_Users AS u
WHERE a.Name = 'Luna'
AND a.Species = 'Cat'
AND u.Username = 'admin_seed'
AND NOT EXISTS (
    SELECT 1 FROM dbo.tbl_MedicalRecords AS m
    WHERE m.AnimalID = a.AnimalID
    AND m.RecordType = 'Checkup'
    AND m.RecordDate = '2026-11-21'
);

-- =============================================
-- 8. SAMPLE ADOPTION APPLICATION
-- Keep the application Submitted.
-- =============================================

INSERT INTO dbo.tbl_Applications
    (AnimalID, AdopterID, Status, AdopterMessage)
SELECT
    a.AnimalID,
    ad.AdopterID,
    'Submitted',
    'I would love to provide Buddy with a safe and caring home.'
FROM dbo.tbl_Animals AS a
CROSS JOIN dbo.tbl_Adopters AS ad
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND ad.FullName = 'Juan Dela Cruz'
AND NOT EXISTS (
    SELECT 1
    FROM dbo.tbl_Applications AS existing
    WHERE existing.AnimalID = a.AnimalID
    AND existing.AdopterID = ad.AdopterID
);

-- =============================================
-- 9. SAMPLE COMPATIBILITY SCORE
-- Six required criteria and their exact weights.
-- Sample total: 90 points.
-- Illustrative seed data, not a live calculation.
-- =============================================

INSERT INTO dbo.tbl_ApplicationScores
    (ApplicationID, TotalScore, SafetyPassed,
     SafetyNotes, ScoreVersion)
SELECT
    app.ApplicationID,
    90.00,
    1,
    'Sample score for database testing. Recalculate through the application service.',
    '1.0'
FROM dbo.tbl_Applications AS app
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND ad.FullName = 'Juan Dela Cruz'
AND app.Status = 'Submitted'
AND NOT EXISTS (
    SELECT 1
    FROM dbo.tbl_ApplicationScores AS s
    WHERE s.ApplicationID = app.ApplicationID
);

-- =============================================
-- 10. SAMPLE SCORE DETAILS
-- Criterion names match CompatibilityScoringService.
-- =============================================

UPDATE d
SET CriterionName = 'Animal Size'
FROM dbo.tbl_ApplicationScoreDetails AS d
INNER JOIN dbo.tbl_ApplicationScores AS s
    ON d.ScoreID = s.ScoreID
INNER JOIN dbo.tbl_Applications AS app
    ON s.ApplicationID = app.ApplicationID
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND ad.FullName = 'Juan Dela Cruz'
AND d.CriterionName = 'Size';

UPDATE d
SET CriterionName = 'Yard / Space'
FROM dbo.tbl_ApplicationScoreDetails AS d
INNER JOIN dbo.tbl_ApplicationScores AS s
    ON d.ScoreID = s.ScoreID
INNER JOIN dbo.tbl_Applications AS app
    ON s.ApplicationID = app.ApplicationID
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND ad.FullName = 'Juan Dela Cruz'
AND d.CriterionName = 'Yard/Space';

-- Insert any missing sample score details.

INSERT INTO dbo.tbl_ApplicationScoreDetails
    (ScoreID, CriterionName, Weight, MatchFactor, EarnedPoints)
SELECT
    s.ScoreID,
    criteria.CriterionName,
    criteria.Weight,
    criteria.MatchFactor,
    criteria.EarnedPoints
FROM dbo.tbl_ApplicationScores AS s
INNER JOIN dbo.tbl_Applications AS app
    ON s.ApplicationID = app.ApplicationID
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
CROSS JOIN (
    SELECT
        'Animal Type' AS CriterionName,
        CAST(20.00 AS DECIMAL(5,2)) AS Weight,
        CAST(1.000 AS DECIMAL(4,3)) AS MatchFactor,
        CAST(20.00 AS DECIMAL(6,2)) AS EarnedPoints

    UNION ALL
    SELECT 'Animal Size', 15.00, 1.000, 15.00

    UNION ALL
    SELECT 'Living Arrangement', 20.00, 1.000, 20.00

    UNION ALL
    SELECT 'Yard / Space', 15.00, 1.000, 15.00

    UNION ALL
    SELECT 'Activity Level', 20.00, 0.500, 10.00

    UNION ALL
    SELECT 'Other Pets', 10.00, 1.000, 10.00
) AS criteria
WHERE a.Name = 'Buddy'
AND a.Species = 'Dog'
AND ad.FullName = 'Juan Dela Cruz'
AND app.Status = 'Submitted'
AND NOT EXISTS (
    SELECT 1
    FROM dbo.tbl_ApplicationScoreDetails AS existing
    WHERE existing.ScoreID = s.ScoreID
    AND existing.CriterionName = criteria.CriterionName
);

-- =============================================
-- 11. DISPLAY SAMPLE DATA
-- =============================================

SELECT UserID, Username, Role
FROM dbo.tbl_Users
WHERE Username IN ('admin_seed', 'adopter_seed');

SELECT *
FROM dbo.tbl_Adopters;

SELECT AnimalID, Name, Species, Status
FROM dbo.tbl_Animals;

SELECT *
FROM dbo.tbl_AnimalRequirements;

SELECT *
FROM dbo.tbl_MedicalRecords;

SELECT
    app.ApplicationID,
    ad.FullName AS AdopterName,
    a.Name AS AnimalName,
    app.Status,
    app.SubmittedAt
FROM dbo.tbl_Applications AS app
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID;

SELECT
    s.TotalScore,
    s.SafetyPassed,
    d.CriterionName,
    d.Weight,
    d.MatchFactor,
    d.EarnedPoints
FROM dbo.tbl_ApplicationScores AS s
INNER JOIN dbo.tbl_Applications AS app
    ON s.ApplicationID = app.ApplicationID
INNER JOIN dbo.tbl_Animals AS a
    ON app.AnimalID = a.AnimalID
INNER JOIN dbo.tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
INNER JOIN dbo.tbl_ApplicationScoreDetails AS d
    ON s.ScoreID = d.ScoreID
WHERE a.Name = 'Buddy'
AND ad.FullName = 'Juan Dela Cruz';

GO
