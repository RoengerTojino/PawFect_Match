USE DB_PawfectMatch;
GO

-- SAMPLE USERS

INSERT INTO tbl_Users
    (Username, Email, PasswordHash, Role)
VALUES
    ('admin_seed', 'admin_seed@example.com', 'sample_hash_admin', 'Admin'),
    ('adopter_seed', 'adopter_seed@example.com', 'sample_hash_adopter', 'Adopter');

GO

SELECT UserID, Username, Email, Role
FROM tbl_Users;
GO

-- SAMPLE ADOPTER

INSERT INTO tbl_Adopters
    (UserID, FullName, Phone, Address, HomeType,
     ActivityLevel, ExperienceLevel)
VALUES
    (
        (SELECT UserID
         FROM tbl_Users
         WHERE Username = 'adopter_seed'),
        'Juan Dela Cruz',
        '09123456789',
        'Valenzuela City',
        'House',
        'Moderate',
        'Beginner'
    );

GO

SELECT *
FROM tbl_Adopters;
GO

-- SAMPLE ANIMALS

INSERT INTO tbl_Animals
    (Name, Species, Breed, Age, Gender, Size,
     ActivityLevel, Description, Status)
VALUES
    ('Buddy', 'Dog', 'Golden Retriever', 3, 'Male',
     'Large', 'High', 'Friendly and playful dog.', 'Available'),

    ('Luna', 'Cat', 'Persian', 2, 'Female',
     'Small', 'Low', 'Calm and affectionate cat.', 'Available');

GO


-- DOG DETAILS

INSERT INTO tbl_Dogs (AnimalID, TrainingStatus)
SELECT AnimalID, 'Basic Training'
FROM tbl_Animals
WHERE Name = 'Buddy' AND Species = 'Dog';

-- CAT DETAILS

INSERT INTO tbl_Cats (AnimalID, Temperament, IndoorPreference)
SELECT AnimalID, 'Gentle', 1
FROM tbl_Animals
WHERE Name = 'Luna' AND Species = 'Cat';

GO

SELECT
    AnimalID,
    Name,
    Species,
    Breed,
    Age,
    Status
FROM tbl_Animals;
GO



-- SAMPLE ANIMAL REQUIREMENTS

INSERT INTO tbl_AnimalRequirements
    (AnimalID, RequiresFencedYard, GoodWithChildren,
     GoodWithOtherPets, MinimumExperience, RequirementNotes,
     RequirementsVerified)
SELECT
    AnimalID,
    0,
    1,
    1,
    'Beginner',
    'Friendly with children and other household pets.',
    1
FROM tbl_Animals
WHERE Name = 'Buddy' AND Species = 'Dog';

INSERT INTO tbl_AnimalRequirements
    (AnimalID, RequiresFencedYard, GoodWithChildren,
     GoodWithOtherPets, MinimumExperience, RequirementNotes,
     RequirementsVerified)
SELECT
    AnimalID,
    0,
    1,
    0,
    'Beginner',
    'Best suited for a calm indoor home.',
    1
FROM tbl_Animals
WHERE Name = 'Luna' AND Species = 'Cat';

GO


-- SAMPLE MEDICAL RECORDS

INSERT INTO tbl_MedicalRecords
    (AnimalID, RecordType, Description, RecordDate, NextDueDate, CreatedBy)
SELECT
    AnimalID,
    'Vaccination',
    'Sample vaccination record for testing.',
    '2026-11-20',
    '2027-11-20',
    (SELECT UserID
     FROM tbl_Users
     WHERE Username = 'admin_seed')
FROM tbl_Animals
WHERE Name = 'Buddy' AND Species = 'Dog';

INSERT INTO tbl_MedicalRecords
    (AnimalID, RecordType, Description, RecordDate, NextDueDate, CreatedBy)
SELECT
    AnimalID,
    'Checkup',
    'Sample general health checkup record for testing.',
    '2026-11-21',
    NULL,
    (SELECT UserID
     FROM tbl_Users
     WHERE Username = 'admin_seed')
FROM tbl_Animals
WHERE Name = 'Luna' AND Species = 'Cat';

GO


SELECT * FROM tbl_AnimalRequirements;
SELECT * FROM tbl_MedicalRecords;
GO


-- SAMPLE ADOPTION APPLICATION

INSERT INTO tbl_Applications
    (AnimalID, AdopterID, Status, AdopterMessage)
SELECT
    a.AnimalID,
    ad.AdopterID,
    'Submitted',
    'I would love to provide Buddy with a safe and caring home.'
FROM tbl_Animals AS a
CROSS JOIN tbl_Adopters AS ad
WHERE a.Name = 'Buddy'
  AND a.Species = 'Dog'
  AND ad.FullName = 'Juan Dela Cruz'
  AND NOT EXISTS (
      SELECT 1
      FROM tbl_Applications AS existing
      WHERE existing.AnimalID = a.AnimalID
        AND existing.AdopterID = ad.AdopterID
  );

GO


SELECT
    app.ApplicationID,
    ad.FullName AS AdopterName,
    an.Name AS AnimalName,
    app.Status,
    app.SubmittedAt
FROM tbl_Applications AS app
INNER JOIN tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
INNER JOIN tbl_Animals AS an
    ON app.AnimalID = an.AnimalID;
GO


-- SAMPLE APPLICATION SCORE

INSERT INTO tbl_ApplicationScores
    (ApplicationID, TotalScore, SafetyPassed, SafetyNotes, ScoreVersion)
SELECT
    app.ApplicationID,
    94.00,
    1,
    'Sample application passed the initial safety assessment.',
    '1.0'
FROM tbl_Applications AS app
INNER JOIN tbl_Animals AS an
    ON app.AnimalID = an.AnimalID
INNER JOIN tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
WHERE an.Name = 'Buddy'
  AND ad.FullName = 'Juan Dela Cruz'
  AND NOT EXISTS (
      SELECT 1
      FROM tbl_ApplicationScores AS existing
      WHERE existing.ApplicationID = app.ApplicationID
  );

GO



-- SAMPLE APPLICATION SCORE DETAILS

INSERT INTO tbl_ApplicationScoreDetails
    (ScoreID, CriterionName, Weight, MatchFactor, EarnedPoints)
SELECT
    s.ScoreID,
    criteria.CriterionName,
    criteria.Weight,
    criteria.MatchFactor,
    criteria.EarnedPoints
FROM tbl_ApplicationScores AS s
CROSS JOIN (
    SELECT 'Home Environment' AS CriterionName,
           CAST(40.00 AS DECIMAL(5,2)) AS Weight,
           CAST(1.000 AS DECIMAL(4,3)) AS MatchFactor,
           CAST(40.00 AS DECIMAL(6,2)) AS EarnedPoints

    UNION ALL

    SELECT 'Activity Level', 30.00, 0.900, 27.00

    UNION ALL

    SELECT 'Experience Level', 20.00, 0.850, 17.00

    UNION ALL

    SELECT 'Animal Preferences', 10.00, 1.000, 10.00
) AS criteria
WHERE s.ApplicationID = (
    SELECT TOP 1 app.ApplicationID
    FROM tbl_Applications AS app
    INNER JOIN tbl_Animals AS an
        ON app.AnimalID = an.AnimalID
    INNER JOIN tbl_Adopters AS ad
        ON app.AdopterID = ad.AdopterID
    WHERE an.Name = 'Buddy'
      AND ad.FullName = 'Juan Dela Cruz'
    ORDER BY app.ApplicationID
)
AND NOT EXISTS (
    SELECT 1
    FROM tbl_ApplicationScoreDetails AS existing
    WHERE existing.ScoreID = s.ScoreID
      AND existing.CriterionName = criteria.CriterionName
);

GO


SELECT
    ad.FullName AS AdopterName,
    an.Name AS AnimalName,
    s.TotalScore,
    s.SafetyPassed,
    d.CriterionName,
    d.EarnedPoints
FROM tbl_ApplicationScores AS s
INNER JOIN tbl_Applications AS app
    ON s.ApplicationID = app.ApplicationID
INNER JOIN tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
INNER JOIN tbl_Animals AS an
    ON app.AnimalID = an.AnimalID
INNER JOIN tbl_ApplicationScoreDetails AS d
    ON s.ScoreID = d.ScoreID;
GO


-- APPROVE THE SAMPLE APPLICATION

UPDATE tbl_Applications
SET
    Status = 'Approved',
    ReviewedBy = (
        SELECT UserID
        FROM tbl_Users
        WHERE Username = 'admin_seed'
    ),
    ReviewedAt = SYSDATETIME(),
    ReviewNotes = 'Sample application approved for database testing.'
WHERE ApplicationID = (
    SELECT TOP 1 app.ApplicationID
    FROM tbl_Applications AS app
    INNER JOIN tbl_Animals AS an
        ON app.AnimalID = an.AnimalID
    INNER JOIN tbl_Adopters AS ad
        ON app.AdopterID = ad.AdopterID
    WHERE an.Name = 'Buddy'
      AND ad.FullName = 'Juan Dela Cruz'
    ORDER BY app.ApplicationID
)
AND Status = 'Submitted';

GO



UPDATE tbl_Animals
SET Status = 'Adopted'
WHERE AnimalID = (
    SELECT TOP 1 app.AnimalID
    FROM tbl_Applications AS app
    INNER JOIN tbl_Animals AS an
        ON app.AnimalID = an.AnimalID
    INNER JOIN tbl_Adopters AS ad
        ON app.AdopterID = ad.AdopterID
    WHERE an.Name = 'Buddy'
      AND ad.FullName = 'Juan Dela Cruz'
    ORDER BY app.ApplicationID
);

GO


-- SAMPLE ADOPTION HISTORY

INSERT INTO tbl_AdoptionHistory
    (ApplicationID, AdoptionDate, Notes)
SELECT
    ApplicationID,
    CONVERT(date, GETDATE()),
    'Sample adoption record for database testing.'
FROM tbl_Applications
WHERE Status = 'Approved'
AND ApplicationID = (
    SELECT TOP 1 app.ApplicationID
    FROM tbl_Applications AS app
    INNER JOIN tbl_Animals AS an
        ON app.AnimalID = an.AnimalID
    INNER JOIN tbl_Adopters AS ad
        ON app.AdopterID = ad.AdopterID
    WHERE an.Name = 'Buddy'
      AND ad.FullName = 'Juan Dela Cruz'
    ORDER BY app.ApplicationID
)
AND NOT EXISTS (
    SELECT 1
    FROM tbl_AdoptionHistory AS history
    WHERE history.ApplicationID = tbl_Applications.ApplicationID
);

GO


SELECT
    h.AdoptionID,
    ad.FullName AS AdopterName,
    an.Name AS AnimalName,
    app.Status AS ApplicationStatus,
    h.AdoptionDate,
    h.Notes
FROM tbl_AdoptionHistory AS h
INNER JOIN tbl_Applications AS app
    ON h.ApplicationID = app.ApplicationID
INNER JOIN tbl_Adopters AS ad
    ON app.AdopterID = ad.AdopterID
INNER JOIN tbl_Animals AS an
    ON app.AnimalID = an.AnimalID;

GO

