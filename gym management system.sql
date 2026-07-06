CREATE DATABASE GymManagementDB;
GO

USE GymManagementDB;
Go

SELECT DB_NAME() AS CurrentDatabase;

CREATE TABLE Roles
(
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName VARCHAR(50)
);
INSERT INTO Roles VALUES ('Admin');
INSERT INTO Roles VALUES ('Member');
INSERT INTO Roles VALUES ('Trainer');

CREATE TABLE Users
(
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50),
    PasswordHash VARCHAR(50),
    RoleID INT,
    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
INSERT INTO Users
VALUES ('Admin', '123', 1);
INSERT INTO Users
VALUES ('Member', '456', 2);
INSERT INTO Users
VALUES ('Trainer', '789', 3);

select * from Roles
select * from Users

DROP TABLE Members
EXEC sp_help 'Members';
ALTER TABLE Members
DROP CONSTRAINT FK_Member_Trainer,FK__Members__UserID__5070F446;


CREATE TABLE Members
(
    MemberID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT UNIQUE,
    TrainerID INT NULL,  
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Gender VARCHAR(20),
    DOB DATE,
    Phone VARCHAR(20),
    Email VARCHAR(100),
    FitnessGoal VARCHAR(100),

    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (TrainerID) REFERENCES Trainers(TrainerID)
);

select * from Members

EXEC sp_help WorkoutPlans
EXEC sp_help DietPlans
SELECT name 
FROM sys.foreign_keys 
WHERE parent_object_id = OBJECT_ID('WorkoutPlans');
SELECT name 
FROM sys.foreign_keys 
WHERE parent_object_id = OBJECT_ID('DietPlans');

ALTER TABLE WorkoutPlans
DROP CONSTRAINT FK__WorkoutPl__Membe__160F4887;
ALTER TABLE DietPlans
DROP CONSTRAINT FK__DietPlans__Membe__1CBC4616;

CREATE TABLE Trainers
(
    TrainerID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT UNIQUE,
    FirstName VARCHAR(50),
    LastName VARCHAR(50),
    Gender VARCHAR(20),
    Specialization VARCHAR(100),
    Phone VARCHAR(20),
    Email VARCHAR(100),
    Salary DECIMAL(10,2),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
--strong FK:
ALTER TABLE Trainers
ADD CONSTRAINT FK_Trainer_User
FOREIGN KEY (UserID) REFERENCES Users(UserID);

select * from Trainers
UPDATE Trainers
SET UserID = 3
WHERE TrainerID = 1;
SELECT * FROM Users

--procedure:
CREATE PROCEDURE AddTrainerWithUser
    @Username VARCHAR(50),
    @Password VARCHAR(50),
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @Gender VARCHAR(20),
    @Specialization VARCHAR(100),
    @Phone VARCHAR(20),
    @Email VARCHAR(100),
    @Salary DECIMAL(10,2)
AS
BEGIN
    DECLARE @UserID INT;
    -- STEP 1: Create User
    INSERT INTO Users (Username, PasswordHash, RoleID)
    VALUES (@Username, @Password, 3);

    SET @UserID = SCOPE_IDENTITY();
    -- STEP 2: Create Trainer
    INSERT INTO Trainers
    (UserID, FirstName, LastName, Gender, Specialization, Phone, Email, Salary)
    VALUES
    (@UserID, @FirstName, @LastName, @Gender, @Specialization, @Phone, @Email, @Salary);
END

--procedure:
CREATE PROCEDURE AddMemberWithUser
    @Username VARCHAR(100),
    @Password VARCHAR(100),
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @Gender VARCHAR(20),
    @DOB DATE,
    @Phone VARCHAR(20),
    @Email VARCHAR(100),
    @Goal VARCHAR(100),
    @TrainerID INT
AS
BEGIN
    DECLARE @UserID INT

    INSERT INTO Users (Username, PasswordHash, RoleID)
    VALUES (@Username, @Password, 2)

    SET @UserID = SCOPE_IDENTITY()

    INSERT INTO Members 
    (UserID, FirstName, LastName, Gender, DOB, Phone, Email, FitnessGoal, TrainerID)
    VALUES 
    (@UserID, @FirstName, @LastName, @Gender, @DOB, @Phone, @Email, @Goal, @TrainerID)
END

CREATE TABLE Payments
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    Amount DECIMAL(10,2),
    PaymentDate DATE,
    PaymentMethod VARCHAR(50),
    Status VARCHAR(50)
);

select * from Payments

CREATE TABLE Memberships
(
    MembershipID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    MembershipType VARCHAR(50),
    StartDate DATE,
    EndDate DATE,
    Price DECIMAL(10,2),
    Status VARCHAR(50)
);

CREATE TABLE WorkoutPlans
(
    WorkoutPlanID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    TrainerID INT,
    PlanName VARCHAR(100),
    StartDate DATE,
    EndDate DATE,
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID),
    FOREIGN KEY (TrainerID) REFERENCES Trainers(TrainerID)
);
select * from WorkoutPlans

CREATE TABLE WorkoutExercises
(
    ExerciseID INT PRIMARY KEY IDENTITY(1,1),
    WorkoutPlanID INT,
    ExerciseName VARCHAR(100),
    Sets INT,
    Reps INT,
    RestTime VARCHAR(50),
    FOREIGN KEY (WorkoutPlanID) REFERENCES WorkoutPlans(WorkoutPlanID)
);

select * from WorkoutExercises

CREATE TABLE Exercises
(
    ExerciseID INT PRIMARY KEY IDENTITY(1,1),
    ExerciseName VARCHAR(100),
    IsInjurySafe BIT
);

INSERT INTO Exercises VALUES
('Push Ups', 1),
('Bench Press', 0),
('Squats', 0),
('Leg Press', 1),
('Plank', 1),
('Deadlift', 0);
INSERT INTO Exercises VALUES 
('Cycling', 1),
 ('Stretching', 1),
('Jumping Jacks', 0),
('Burpees', 0),
('Yoga', 1);

--add exercise procedure:
CREATE PROCEDURE AddExerciseSmart
    @WorkoutPlanID INT,
    @ExerciseID INT,
    @Sets INT,
    @Reps INT
AS
BEGIN
    DECLARE @MemberID INT;
    DECLARE @IsSafe BIT;
    -- get member
    SELECT @MemberID = MemberID 
    FROM WorkoutPlans 
    WHERE WorkoutPlanID = @WorkoutPlanID;
    -- check injury
    DECLARE @InjuryCount INT;
    SELECT @InjuryCount = COUNT(*) 
    FROM Injuries 
    WHERE MemberID = @MemberID 
    AND RecoveryStatus != 'Recovered';
    -- check exercise safe
    SELECT @IsSafe = IsInjurySafe 
    FROM Exercises 
    WHERE ExerciseID = @ExerciseID;

    IF (@InjuryCount > 0 AND @IsSafe = 0)
    BEGIN
        RAISERROR('Member injured! Only safe exercises allowed.',16,1);
        RETURN;
    END
    INSERT INTO WorkoutExercises
    (WorkoutPlanID, ExerciseID, Sets, Reps)
    VALUES
    (@WorkoutPlanID, @ExerciseID, @Sets, @Reps);
END
--alter procedure of exercises:
CREATE OR ALTER PROCEDURE AddExerciseSmart
    @WorkoutPlanID INT,
    @ExerciseName VARCHAR(100),
    @Sets INT,
    @Reps INT
AS
BEGIN
    INSERT INTO WorkoutExercises
    (WorkoutPlanID, ExerciseName, Sets, Reps)
    VALUES
    (@WorkoutPlanID, @ExerciseName, @Sets, @Reps)
END

CREATE TABLE DietPlans
(
    DietPlanID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    TrainerID INT,
    PlanName VARCHAR(100),
    StartDate DATE,
    EndDate DATE,
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID),
    FOREIGN KEY (TrainerID) REFERENCES Trainers(TrainerID)
);

CREATE TABLE DietMeals
(
    MealID INT PRIMARY KEY IDENTITY(1,1),
    DietPlanID INT,
    MealName VARCHAR(100),
    Calories INT,
    Protein INT,
    Carbs INT,
    Fats INT,
    FOREIGN KEY (DietPlanID) REFERENCES DietPlans(DietPlanID)
);

CREATE TABLE Attendance
(
    AttendanceID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    Date DATE,
    Status VARCHAR(20),
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);

CREATE TABLE Injuries
(
    InjuryID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    InjuryType VARCHAR(100),
    Description VARCHAR(200),
    InjuryDate DATE,
    RecoveryStatus VARCHAR(50),
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);

CREATE TABLE InjuryRecoveryPlans
(
    RecoveryPlanID INT PRIMARY KEY IDENTITY(1,1),
    InjuryID INT,
    ExerciseName VARCHAR(100),
    Instructions VARCHAR(200),
    DurationDays INT,
    FOREIGN KEY (InjuryID) REFERENCES Injuries(InjuryID)
);
--procedure of recovery plan:
CREATE PROCEDURE GenerateRecoveryPlan
@InjuryID INT
AS
BEGIN
    DECLARE @InjuryType VARCHAR(100)
    SELECT @InjuryType = InjuryType
    FROM Injuries
    WHERE InjuryID = @InjuryID

    IF @InjuryType = 'Back Pain'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Cat-Cow Stretch', 'Slow spine movement', 7),
        (@InjuryID, 'Pelvic Tilt', 'Strengthen lower back', 10)
    END

    ELSE IF @InjuryType = 'Knee Injury'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Leg Raise', 'No knee bending', 10),
        (@InjuryID, 'Hamstring Stretch', 'Gentle stretch', 12)
    END

    ELSE IF @InjuryType = 'Shoulder Injury'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Arm Circles', 'Light rotation only', 7),
        (@InjuryID, 'Wall Push', 'Avoid heavy load', 10)
    END
 
    ELSE IF @InjuryType = 'Muscle Strain'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Light Stretching', 'Do slowly', 5),
        (@InjuryID, 'Walking', 'Low intensity', 5)
    END
  
    ELSE IF @InjuryType = 'Ligament Tear'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Isometric Exercise', 'No movement hold', 15),
        (@InjuryID, 'Balance Training', 'Improve stability', 20)
    END
   
    ELSE IF @InjuryType = 'Fracture'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Rest Only', 'No exercise', 20),
        (@InjuryID, 'Physio Guided Movement', 'Doctor advised only', 30)
    END
    
    ELSE IF @InjuryType = 'Sprain'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Ankle Rotation', 'Slow movement', 7),
        (@InjuryID, 'Resistance Band', 'Light strength', 10)
    END
    
    ELSE IF @InjuryType = 'Neck Pain'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Neck Tilt', 'Slow movement', 5),
        (@InjuryID, 'Shoulder Shrug', 'Relax muscles', 7)
    END
    
    ELSE IF @InjuryType = 'Ankle Injury'
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Toe Raise', 'Light pressure', 7),
        (@InjuryID, 'Heel Walk', 'Balance exercise', 10)
    END

    -- DEFAULT
    ELSE
    BEGIN
        INSERT INTO InjuryRecoveryPlans VALUES
        (@InjuryID, 'Walking', 'Light activity only', 5)
    END
END
--trigger to automate it:
CREATE TRIGGER trg_AutoRecoveryPlan
ON Injuries
AFTER INSERT
AS
BEGIN
    DECLARE @InjuryID INT

    DECLARE injury_cursor CURSOR FOR
    SELECT InjuryID FROM inserted

    OPEN injury_cursor
    FETCH NEXT FROM injury_cursor INTO @InjuryID

    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXEC GenerateRecoveryPlan @InjuryID
        FETCH NEXT FROM injury_cursor INTO @InjuryID
    END

    CLOSE injury_cursor
    DEALLOCATE injury_cursor
END

CREATE TABLE AIRecommendations
(
    RecommendationID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    RecommendationType VARCHAR(50), -- Workout / Diet / Injury
    RecommendationText VARCHAR(300),
    Date DATE,
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);

CREATE TABLE RecommendationLogs
(
    LogID INT PRIMARY KEY IDENTITY(1,1),
    MemberID INT,
    InputData VARCHAR(200),
    OutputRecommendation VARCHAR(300),
    Date DATE,
    FOREIGN KEY (MemberID) REFERENCES Members(MemberID)
);

INSERT INTO WorkoutExercises VALUES (1,'Push Ups',3,15,'30 sec')
INSERT INTO DietMeals VALUES (1,'Oats',200,10,30,5)


SELECT * FROM WorkoutPlans
SELECT * FROM DietPlans
SELECT * FROM Payments
SELECT * FROM Attendance
SELECT * FROM Injuries
SELECT * FROM InjuryRecoveryPlans
SELECT * FROM AIRecommendations

truncate table Attendace
--check ( trigger made or not)
SELECT * FROM sys.triggers WHERE name = 'trg_AutoRecoveryPlan'

-- =============================================
-- 1. ADD STREAK TABLES
-- =============================================

-- Member Streaks Tracking Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='MemberStreaks' AND xtype='U')
BEGIN
    CREATE TABLE MemberStreaks (
        StreakID INT IDENTITY(1,1) PRIMARY KEY,
        MemberID INT NOT NULL,
        CurrentStreakMonths INT DEFAULT 0,
        LongestStreakMonths INT DEFAULT 0,
        CurrentAttendanceDays INT DEFAULT 0,
        LongestAttendanceDays INT DEFAULT 0,
        LastPaymentDate DATE NULL,
        LastAttendanceDate DATE NULL,
        IsStreakActive BIT DEFAULT 0,
        DiscountEligibleForNextMonth BIT DEFAULT 0,
        DiscountClaimed BIT DEFAULT 0,
        StreakStartDate DATE NULL,
        FOREIGN KEY (MemberID) REFERENCES Members(MemberID) ON DELETE CASCADE
    );
END

-- Streak History Table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='StreakHistory' AND xtype='U')
BEGIN
    CREATE TABLE StreakHistory (
        HistoryID INT IDENTITY(1,1) PRIMARY KEY,
        MemberID INT NOT NULL,
        StreakMonth INT NOT NULL,
        AchievedDate DATE NOT NULL,
        DiscountGiven BIT DEFAULT 0,
        DiscountPercentage INT DEFAULT 40,
        AdminNotified BIT DEFAULT 0,
        FOREIGN KEY (MemberID) REFERENCES Members(MemberID) ON DELETE CASCADE
    );
END

-- Add Approval Columns to Attendance
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'IsApproved' AND object_id = OBJECT_ID('Attendance'))
BEGIN
    ALTER TABLE Attendance ADD 
        IsApproved BIT DEFAULT 0,
        ApprovedBy INT NULL,
        ApprovedDate DATE NULL;
END

-- Add Discount Columns to Payments
IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'DiscountApplied' AND object_id = OBJECT_ID('Payments'))
BEGIN
    ALTER TABLE Payments ADD 
        DiscountApplied DECIMAL(5,2) DEFAULT 0,
        OriginalAmount DECIMAL(10,2) DEFAULT 0;
END

-- =============================================
-- 2. STORED PROCEDURES
-- =============================================

-- Stored Procedure: Update Streak on Attendance Approval
CREATE OR ALTER PROCEDURE sp_UpdateStreakOnApproval
    @MemberID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CurrentStreakDays INT = 0;
    DECLARE @CurrentStreakMonths INT = 0;
    DECLARE @Today DATE = GETDATE();
    
    -- Calculate consecutive approved attendance days
    ;WITH ConsecutiveDays AS (
        SELECT 
            Date,
            ROW_NUMBER() OVER (ORDER BY Date) - 
            DATEDIFF(DAY, '2000-01-01', Date) AS Grp
        FROM Attendance 
        WHERE MemberID = @MemberID AND IsApproved = 1
    )
    SELECT @CurrentStreakDays = COUNT(*)
    FROM ConsecutiveDays
    GROUP BY Grp
    ORDER BY MAX(Date) DESC
    OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY;
    
    SET @CurrentStreakDays = ISNULL(@CurrentStreakDays, 0);
    SET @CurrentStreakMonths = @CurrentStreakDays / 30;
    
    -- Update MemberStreaks table
    IF EXISTS (SELECT 1 FROM MemberStreaks WHERE MemberID = @MemberID)
    BEGIN
        UPDATE MemberStreaks 
        SET 
            CurrentStreakMonths = @CurrentStreakMonths,
            CurrentAttendanceDays = @CurrentStreakDays,
            LastAttendanceDate = @Today,
            LongestAttendanceDays = CASE 
                WHEN @CurrentStreakDays > LongestAttendanceDays THEN @CurrentStreakDays 
                ELSE LongestAttendanceDays 
            END,
            LongestStreakMonths = CASE 
                WHEN @CurrentStreakMonths > LongestStreakMonths THEN @CurrentStreakMonths 
                ELSE LongestStreakMonths 
            END,
            DiscountEligibleForNextMonth = CASE 
                WHEN @CurrentStreakDays >= 30 AND DiscountClaimed = 0 THEN 1 
                ELSE DiscountEligibleForNextMonth 
            END,
            IsStreakActive = CASE WHEN @CurrentStreakDays > 0 THEN 1 ELSE 0 END
        WHERE MemberID = @MemberID;
    END
    ELSE
    BEGIN
        INSERT INTO MemberStreaks (
            MemberID, CurrentStreakMonths, CurrentAttendanceDays, 
            LastAttendanceDate, StreakStartDate, IsStreakActive
        )
        VALUES (@MemberID, @CurrentStreakMonths, @CurrentStreakDays, @Today, @Today, 1);
    END
    
    -- Log streak milestones to history
    IF @CurrentStreakDays >= 30 AND @CurrentStreakMonths >= 1
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM StreakHistory 
            WHERE MemberID = @MemberID AND StreakMonth = @CurrentStreakMonths
        )
        BEGIN
            INSERT INTO StreakHistory (MemberID, StreakMonth, AchievedDate, AdminNotified)
            VALUES (@MemberID, @CurrentStreakMonths, GETDATE(), 0);
        END
    END
END
GO

-- Stored Procedure: Update Streak on Payment
CREATE OR ALTER PROCEDURE sp_UpdateStreakOnPayment
    @MemberID INT,
    @PaymentAmount DECIMAL(10,2),
    @PaymentDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @LastPaymentDate DATE;
    DECLARE @CurrentStreakMonths INT;
    DECLARE @IsDiscountEligible BIT = 0;
    
    IF EXISTS (SELECT 1 FROM MemberStreaks WHERE MemberID = @MemberID)
    BEGIN
        SELECT @LastPaymentDate = LastPaymentDate, 
               @CurrentStreakMonths = CurrentStreakMonths,
               @IsDiscountEligible = DiscountEligibleForNextMonth
        FROM MemberStreaks WHERE MemberID = @MemberID;
        
        IF @IsDiscountEligible = 1
        BEGIN
            UPDATE MemberStreaks SET DiscountClaimed = 1, DiscountEligibleForNextMonth = 0
            WHERE MemberID = @MemberID;
        END
        
        UPDATE MemberStreaks SET LastPaymentDate = @PaymentDate
        WHERE MemberID = @MemberID;
    END
    ELSE
    BEGIN
        INSERT INTO MemberStreaks (MemberID, CurrentStreakMonths, LastPaymentDate, IsStreakActive)
        VALUES (@MemberID, 1, @PaymentDate, 1);
    END
END
GO

-- View for Pending Attendance
CREATE OR ALTER VIEW vw_PendingAttendance
AS
SELECT 
    a.AttendanceID,
    a.MemberID,
    m.FirstName + ' ' + m.LastName AS MemberName,
    a.Date,
    FORMAT(a.Date, 'dd MMM yyyy') AS FormattedDate,
    a.IsApproved
FROM Attendance a
INNER JOIN Members m ON a.MemberID = m.MemberID
WHERE a.IsApproved = 0
ORDER BY a.Date ASC
GO

-- View for Streak Notifications
CREATE OR ALTER VIEW vw_StreakNotifications
AS
SELECT 
    sh.HistoryID,
    sh.MemberID,
    m.FirstName + ' ' + m.LastName AS MemberName,
    sh.StreakMonth,
    sh.AchievedDate,
    sh.AdminNotified
FROM StreakHistory sh
INNER JOIN Members m ON sh.MemberID = m.MemberID
WHERE sh.AdminNotified = 0
ORDER BY sh.AchievedDate DESC
GO

-- View for Pending Attendance
CREATE OR ALTER VIEW vw_PendingAttendance
AS
SELECT
    a.AttendanceID,
    a.MemberID,
    m.FirstName + ' ' + m.LastName AS MemberName,
    a.Date,
    FORMAT(a.Date, 'dd MMM yyyy') AS FormattedDate,
    a.IsApproved
FROM Attendance a
INNER JOIN Members m
    ON a.MemberID = m.MemberID
WHERE a.IsApproved = 0;
GO

-- View for Streak Notifications
CREATE OR ALTER VIEW vw_StreakNotifications
AS
SELECT
    sh.HistoryID,
    sh.MemberID,
    m.FirstName + ' ' + m.LastName AS MemberName,
    sh.StreakMonth,
    sh.AchievedDate,
    sh.AdminNotified
FROM StreakHistory sh
INNER JOIN Members m
    ON sh.MemberID = m.MemberID
WHERE sh.AdminNotified = 0;
GO

SELECT *
FROM vw_PendingAttendance
ORDER BY Date ASC;
SELECT *
FROM vw_StreakNotifications
ORDER BY AchievedDate DESC;
