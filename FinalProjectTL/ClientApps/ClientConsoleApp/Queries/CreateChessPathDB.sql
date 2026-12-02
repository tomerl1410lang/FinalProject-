/*
    ChessPath database
    SQL Server script

    Creates the ChessPathDB database (if it does not exist) and the tables
    needed for the first version of the ChessPath application.

    Safe to run more than once: existing databases and tables are not dropped.
*/

USE master;
GO

IF DB_ID(N'ChessPathDB') IS NULL
BEGIN
    CREATE DATABASE ChessPathDB;
END;
GO

USE ChessPathDB;
GO

/* 1. Users: account details and access role. */
IF OBJECT_ID(N'dbo.UsersTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UsersTbl
    (
        UserID       INT IDENTITY(1,1) NOT NULL,
        Username     NVARCHAR(50) NOT NULL,
        Email        NVARCHAR(254) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        UserRole     NVARCHAR(10) NOT NULL
            CONSTRAINT DF_UsersTbl_UserRole DEFAULT (N'Player'),
        CreatedAt    DATETIME2(0) NOT NULL
            CONSTRAINT DF_UsersTbl_CreatedAt DEFAULT (SYSDATETIME()),
        IsActive     BIT NOT NULL
            CONSTRAINT DF_UsersTbl_IsActive DEFAULT (1),

        CONSTRAINT PK_UsersTbl PRIMARY KEY (UserID),
        CONSTRAINT UQ_UsersTbl_Username UNIQUE (Username),
        CONSTRAINT UQ_UsersTbl_Email UNIQUE (Email),
        CONSTRAINT CK_UsersTbl_UserRole CHECK (UserRole IN (N'Player', N'Admin'))
    );
END;
GO

/* 2. Player profile: preferences selected when the player creates a path. */
IF OBJECT_ID(N'dbo.PlayerProfilesTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlayerProfilesTbl
    (
        ProfileID       INT IDENTITY(1,1) NOT NULL,
        UserID          INT NOT NULL,
        ChessStyle      NVARCHAR(20) NOT NULL,
        DailyGameTarget INT NOT NULL,
        CreatedAt       DATETIME2(0) NOT NULL
            CONSTRAINT DF_PlayerProfilesTbl_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_PlayerProfilesTbl PRIMARY KEY (ProfileID),
        CONSTRAINT UQ_PlayerProfilesTbl_UserID UNIQUE (UserID),
        CONSTRAINT FK_PlayerProfilesTbl_UsersTbl FOREIGN KEY (UserID)
            REFERENCES dbo.UsersTbl(UserID),
        CONSTRAINT CK_PlayerProfilesTbl_ChessStyle
            CHECK (ChessStyle IN (N'Offensive', N'Defensive', N'Positional', N'Balanced')),
        CONSTRAINT CK_PlayerProfilesTbl_DailyGameTarget
            CHECK (DailyGameTarget BETWEEN 1 AND 50)
    );
END;
GO

/* 3. Games: one row for each game recorded by a user. Moves are stored as text/PGN. */
IF OBJECT_ID(N'dbo.GamesTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GamesTbl
    (
        GameID      INT IDENTITY(1,1) NOT NULL,
        UserID      INT NOT NULL,
        PlayedAt    DATETIME2(0) NOT NULL
            CONSTRAINT DF_GamesTbl_PlayedAt DEFAULT (SYSDATETIME()),
        PlayerColor NVARCHAR(5) NOT NULL,
        OpponentElo INT NULL,
        GameResult  NVARCHAR(10) NOT NULL,
        MovesPgn    NVARCHAR(MAX) NULL,
        CreatedAt   DATETIME2(0) NOT NULL
            CONSTRAINT DF_GamesTbl_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_GamesTbl PRIMARY KEY (GameID),
        CONSTRAINT FK_GamesTbl_UsersTbl FOREIGN KEY (UserID)
            REFERENCES dbo.UsersTbl(UserID),
        CONSTRAINT CK_GamesTbl_PlayerColor
            CHECK (PlayerColor IN (N'White', N'Black')),
        CONSTRAINT CK_GamesTbl_OpponentElo
            CHECK (OpponentElo IS NULL OR OpponentElo BETWEEN 0 AND 4000),
        CONSTRAINT CK_GamesTbl_GameResult
            CHECK (GameResult IN (N'Win', N'Draw', N'Loss'))
    );
END;
GO

/* 4. Reflections: one optional reflection for each recorded game. */
IF OBJECT_ID(N'dbo.ReflectionsTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ReflectionsTbl
    (
        ReflectionID  INT IDENTITY(1,1) NOT NULL,
        GameID        INT NOT NULL,
        WhatWentWell  NVARCHAR(MAX) NULL,
        Difficulties  NVARCHAR(MAX) NULL,
        MainMistake   NVARCHAR(MAX) NULL,
        LessonLearned NVARCHAR(MAX) NULL,
        NextTimeFocus NVARCHAR(MAX) NULL,
        CreatedAt     DATETIME2(0) NOT NULL
            CONSTRAINT DF_ReflectionsTbl_CreatedAt DEFAULT (SYSDATETIME()),
        UpdatedAt     DATETIME2(0) NULL,

        CONSTRAINT PK_ReflectionsTbl PRIMARY KEY (ReflectionID),
        CONSTRAINT UQ_ReflectionsTbl_GameID UNIQUE (GameID),
        CONSTRAINT FK_ReflectionsTbl_GamesTbl FOREIGN KEY (GameID)
            REFERENCES dbo.GamesTbl(GameID)
    );
END;
GO

/* 5. Rating history: each row records the user's ELO at a particular time.
      The most recent row is used as the user's latest recorded rating. */
IF OBJECT_ID(N'dbo.RatingHistoryTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RatingHistoryTbl
    (
        RatingHistoryID INT IDENTITY(1,1) NOT NULL,
        UserID          INT NOT NULL,
        GameID          INT NULL,
        EloRating       INT NOT NULL,
        RecordedAt      DATETIME2(0) NOT NULL
            CONSTRAINT DF_RatingHistoryTbl_RecordedAt DEFAULT (SYSDATETIME()),
        Notes           NVARCHAR(500) NULL,

        CONSTRAINT PK_RatingHistoryTbl PRIMARY KEY (RatingHistoryID),
        CONSTRAINT FK_RatingHistoryTbl_UsersTbl FOREIGN KEY (UserID)
            REFERENCES dbo.UsersTbl(UserID),
        CONSTRAINT FK_RatingHistoryTbl_GamesTbl FOREIGN KEY (GameID)
            REFERENCES dbo.GamesTbl(GameID),
        CONSTRAINT CK_RatingHistoryTbl_EloRating
            CHECK (EloRating BETWEEN 0 AND 4000)
    );
END;
GO

/* 6. Goals: for example, target ELO, games per day, or games per week.
      TargetValue stores the numeric target for the selected GoalType. */
IF OBJECT_ID(N'dbo.GoalsTbl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GoalsTbl
    (
        GoalID       INT IDENTITY(1,1) NOT NULL,
        UserID       INT NOT NULL,
        GoalType     NVARCHAR(20) NOT NULL,
        TargetValue  INT NOT NULL,
        StartDate    DATE NOT NULL
            CONSTRAINT DF_GoalsTbl_StartDate DEFAULT (CONVERT(DATE, SYSDATETIME())),
        EndDate      DATE NULL,
        IsActive     BIT NOT NULL
            CONSTRAINT DF_GoalsTbl_IsActive DEFAULT (1),
        IsCompleted  BIT NOT NULL
            CONSTRAINT DF_GoalsTbl_IsCompleted DEFAULT (0),
        CreatedAt    DATETIME2(0) NOT NULL
            CONSTRAINT DF_GoalsTbl_CreatedAt DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_GoalsTbl PRIMARY KEY (GoalID),
        CONSTRAINT FK_GoalsTbl_UsersTbl FOREIGN KEY (UserID)
            REFERENCES dbo.UsersTbl(UserID),
        CONSTRAINT CK_GoalsTbl_GoalType
            CHECK (GoalType IN (N'TargetElo', N'DailyGames', N'WeeklyGames')),
        CONSTRAINT CK_GoalsTbl_TargetValue CHECK (TargetValue > 0),
        CONSTRAINT CK_GoalsTbl_DateRange CHECK (EndDate IS NULL OR EndDate >= StartDate)
    );
END;
GO

/* Helpful indexes for loading a user's game and rating history. */
IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_GamesTbl_UserID_PlayedAt'
      AND object_id = OBJECT_ID(N'dbo.GamesTbl')
)
BEGIN
    CREATE INDEX IX_GamesTbl_UserID_PlayedAt
        ON dbo.GamesTbl(UserID, PlayedAt DESC);
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_RatingHistoryTbl_UserID_RecordedAt'
      AND object_id = OBJECT_ID(N'dbo.RatingHistoryTbl')
)
BEGIN
    CREATE INDEX IX_RatingHistoryTbl_UserID_RecordedAt
        ON dbo.RatingHistoryTbl(UserID, RecordedAt DESC);
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_GoalsTbl_UserID_IsActive'
      AND object_id = OBJECT_ID(N'dbo.GoalsTbl')
)
BEGIN
    CREATE INDEX IX_GoalsTbl_UserID_IsActive
        ON dbo.GoalsTbl(UserID, IsActive);
END;
GO

PRINT N'ChessPathDB and its tables are ready.';
GO
