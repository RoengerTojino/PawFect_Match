
-- =============================================
-- PAWFECT MATCH DATABASE
-- Database: DB_PawfectMatch
-- Source: Project Specification, Appendix A
-- =============================================

-- 1. CREATE DATABASE
CREATE DATABASE DB_PawfectMatch;
GO

USE DB_PawfectMatch;
GO

-- =============================================
-- 2. USERS TABLE
-- =============================================

CREATE TABLE tbl_Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(254) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(20) NOT NULL
        CHECK (Role IN ('Admin', 'Adopter')),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

-- =============================================
-- 3. ADOPTERS TABLE
-- =============================================

CREATE TABLE tbl_Adopters (
    AdopterID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    FullName NVARCHAR(120) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Address NVARCHAR(300) NULL,
    PreferredAnimal NVARCHAR(20) NOT NULL DEFAULT 'No preference',
    PreferredSize NVARCHAR(20) NOT NULL DEFAULT 'No preference',
    HomeType NVARCHAR(30) NOT NULL,
    HasYard BIT NOT NULL DEFAULT 0,
    HasFencedYard BIT NOT NULL DEFAULT 0,
    ActivityLevel NVARCHAR(20) NOT NULL,
    HasOtherPets BIT NOT NULL DEFAULT 0,
    OtherPetDetails NVARCHAR(500) NULL,
    HasChildren BIT NOT NULL DEFAULT 0,
    ChildrenAgeGroup NVARCHAR(50) NULL,
    ExperienceLevel NVARCHAR(30) NOT NULL,

    CONSTRAINT FK_Adopters_Users
        FOREIGN KEY (UserID)
        REFERENCES tbl_Users(UserID)
);

-- =============================================
-- 4. ANIMALS TABLE
-- =============================================

CREATE TABLE tbl_Animals (
    AnimalID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL,
    Species NVARCHAR(20) NOT NULL
        CHECK (Species IN ('Dog', 'Cat')),
    Breed NVARCHAR(80) NULL,
    Age INT NOT NULL CHECK (Age >= 0),
    Gender NVARCHAR(20) NOT NULL,
    Size NVARCHAR(20) NOT NULL,
    ActivityLevel NVARCHAR(20) NOT NULL,
    Description NVARCHAR(1000) NULL,
    PhotoPath NVARCHAR(500) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Available'
        CHECK (Status IN ('Available', 'On Hold', 'Adopted', 'Archived')),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    IsArchived BIT NOT NULL DEFAULT 0
);

-- =============================================
-- 5. DOGS TABLE
-- =============================================

CREATE TABLE tbl_Dogs (
    AnimalID INT PRIMARY KEY,
    TrainingStatus NVARCHAR(50) NULL,

    CONSTRAINT FK_Dogs_Animals
        FOREIGN KEY (AnimalID)
        REFERENCES tbl_Animals(AnimalID)
);

-- =============================================
-- 6. CATS TABLE
-- =============================================

CREATE TABLE tbl_Cats (
    AnimalID INT PRIMARY KEY,
    Temperament NVARCHAR(80) NULL,
    IndoorPreference BIT NULL,

    CONSTRAINT FK_Cats_Animals
        FOREIGN KEY (AnimalID)
        REFERENCES tbl_Animals(AnimalID)
);

-- =============================================
-- 7. ANIMAL REQUIREMENTS TABLE
-- =============================================

CREATE TABLE tbl_AnimalRequirements (
    AnimalID INT PRIMARY KEY,
    RequiresFencedYard BIT NOT NULL DEFAULT 0,
    GoodWithChildren BIT NULL,
    GoodWithOtherPets BIT NULL,
    MinimumExperience NVARCHAR(30) NULL,
    RequirementNotes NVARCHAR(1000) NULL,
    RequirementsVerified BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_Requirements_Animals
        FOREIGN KEY (AnimalID)
        REFERENCES tbl_Animals(AnimalID)
);

-- =============================================
-- 8. MEDICAL RECORDS TABLE
-- =============================================

CREATE TABLE tbl_MedicalRecords (
    MedicalRecordID INT IDENTITY(1,1) PRIMARY KEY,
    AnimalID INT NOT NULL,
    RecordType NVARCHAR(40) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    RecordDate DATE NOT NULL,
    NextDueDate DATE NULL,
    CreatedBy INT NOT NULL,
    IsArchived BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_Medical_Animals
        FOREIGN KEY (AnimalID)
        REFERENCES tbl_Animals(AnimalID),

    CONSTRAINT FK_Medical_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES tbl_Users(UserID)
);

-- =============================================
-- 9. APPLICATIONS TABLE
-- =============================================

CREATE TABLE tbl_Applications (
    ApplicationID INT IDENTITY(1,1) PRIMARY KEY,
    AnimalID INT NOT NULL,
    AdopterID INT NOT NULL,
    SubmittedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Submitted'
        CHECK (Status IN (
            'Submitted',
            'UnderReview',
            'Approved',
            'Rejected',
            'Withdrawn'
        )),
    AdopterMessage NVARCHAR(1000) NULL,
    ReviewedBy INT NULL,
    ReviewedAt DATETIME2 NULL,
    ReviewNotes NVARCHAR(1000) NULL,

    CONSTRAINT FK_Applications_Animals
        FOREIGN KEY (AnimalID)
        REFERENCES tbl_Animals(AnimalID),

    CONSTRAINT FK_Applications_Adopters
        FOREIGN KEY (AdopterID)
        REFERENCES tbl_Adopters(AdopterID),

    CONSTRAINT FK_Applications_Reviewer
        FOREIGN KEY (ReviewedBy)
        REFERENCES tbl_Users(UserID)
);

-- =============================================
-- 10. APPLICATION SCORES TABLE
-- =============================================

CREATE TABLE tbl_ApplicationScores (
    ScoreID INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationID INT NOT NULL UNIQUE,
    TotalScore DECIMAL(5,2) NOT NULL
        CHECK (TotalScore BETWEEN 0 AND 100),
    SafetyPassed BIT NOT NULL,
    SafetyNotes NVARCHAR(1000) NULL,
    ScoreVersion NVARCHAR(20) NOT NULL,
    CalculatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Scores_Applications
        FOREIGN KEY (ApplicationID)
        REFERENCES tbl_Applications(ApplicationID)
);

-- =============================================
-- 11. APPLICATION SCORE DETAILS TABLE
-- =============================================

CREATE TABLE tbl_ApplicationScoreDetails (
    ScoreDetailID INT IDENTITY(1,1) PRIMARY KEY,
    ScoreID INT NOT NULL,
    CriterionName NVARCHAR(80) NOT NULL,
    Weight DECIMAL(5,2) NOT NULL
        CHECK (Weight >= 0),
    MatchFactor DECIMAL(4,3) NOT NULL
        CHECK (MatchFactor BETWEEN 0 AND 1),
    EarnedPoints DECIMAL(6,2) NOT NULL
        CHECK (EarnedPoints >= 0),

    CONSTRAINT FK_ScoreDetails_Scores
        FOREIGN KEY (ScoreID)
        REFERENCES tbl_ApplicationScores(ScoreID)
);

-- =============================================
-- 12. ADOPTION HISTORY TABLE
-- =============================================

CREATE TABLE tbl_AdoptionHistory (
    AdoptionID INT IDENTITY(1,1) PRIMARY KEY,
    ApplicationID INT NOT NULL UNIQUE,
    AdoptionDate DATE NOT NULL
        DEFAULT CONVERT(date, GETDATE()),
    Notes NVARCHAR(1000) NULL,

    CONSTRAINT FK_History_Applications
        FOREIGN KEY (ApplicationID)
        REFERENCES tbl_Applications(ApplicationID)
);

GO

-- =============================================
-- 13. DATABASE INDEXES
-- =============================================

CREATE INDEX IX_Animals_Status_Species
    ON tbl_Animals(Status, Species);

CREATE INDEX IX_Applications_Status_SubmittedAt
    ON tbl_Applications(Status, SubmittedAt);

CREATE INDEX IX_MedicalRecords_AnimalID_RecordDate
    ON tbl_MedicalRecords(AnimalID, RecordDate DESC);

-- Prevent duplicate active applications by the same adopter
-- for the same animal.
CREATE UNIQUE INDEX UX_Applications_Active
    ON tbl_Applications(AdopterID, AnimalID)
    WHERE Status IN ('Submitted', 'UnderReview', 'Approved');

-- Prevent more than one approved application for the same animal.
CREATE UNIQUE INDEX UX_Applications_OneApprovedPerAnimal
    ON tbl_Applications(AnimalID)
    WHERE Status = 'Approved';

GO
