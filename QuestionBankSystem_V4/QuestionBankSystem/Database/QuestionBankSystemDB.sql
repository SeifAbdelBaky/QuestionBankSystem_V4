IF DB_ID(N'QuestionBankSystemDB') IS NULL
    CREATE DATABASE QuestionBankSystemDB;
GO
USE QuestionBankSystemDB;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordText NVARCHAR(100) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Student','Instructor')),
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
GO

IF OBJECT_ID(N'dbo.Questions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Questions
    (
        QuestionID INT IDENTITY(1,1) PRIMARY KEY,
        QuestionText NVARCHAR(500) NOT NULL,
        Subject NVARCHAR(80) NOT NULL,
        Difficulty NVARCHAR(20) NOT NULL CHECK (Difficulty IN ('Easy','Medium','Hard')),
        Option1 NVARCHAR(250) NOT NULL,
        Option2 NVARCHAR(250) NOT NULL,
        Option3 NVARCHAR(250) NOT NULL,
        Option4 NVARCHAR(250) NOT NULL,
        CorrectAnswer NVARCHAR(20) NOT NULL CHECK (CorrectAnswer IN ('Option 1','Option 2','Option 3','Option 4')),
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );
END;
GO

IF OBJECT_ID(N'dbo.QuizAttempts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuizAttempts
    (
        AttemptID INT IDENTITY(1,1) PRIMARY KEY,
        UserID INT NOT NULL,
        Score INT NOT NULL,
        TotalQuestions INT NOT NULL,
        AttemptDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT FK_QuizAttempts_Users FOREIGN KEY(UserID) REFERENCES dbo.Users(UserID)
    );
END;
GO

IF OBJECT_ID(N'dbo.QuizAnswers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.QuizAnswers
    (
        QuizAnswerID INT IDENTITY(1,1) PRIMARY KEY,
        AttemptID INT NOT NULL,
        QuestionID INT NOT NULL,
        SelectedAnswer NVARCHAR(20) NOT NULL,
        IsCorrect BIT NOT NULL,
        CONSTRAINT FK_QuizAnswers_Attempts FOREIGN KEY(AttemptID) REFERENCES dbo.QuizAttempts(AttemptID),
        CONSTRAINT FK_QuizAnswers_Questions FOREIGN KEY(QuestionID) REFERENCES dbo.Questions(QuestionID)
    );
END;
GO

-- Optional demonstration seed data. Run only when the Questions table is empty.
IF NOT EXISTS (SELECT 1 FROM dbo.Questions)
BEGIN
    INSERT INTO dbo.Questions
    (QuestionText, Subject, Difficulty, Option1, Option2, Option3, Option4, CorrectAnswer)
    VALUES
    (N'What does CPU stand for?', N'Computer Science', N'Easy',
     N'Central Processing Unit', N'Computer Personal Unit', N'Central Program Utility', N'Control Processing User', N'Option 1'),
    (N'Which language is commonly used with Windows Forms?', N'Programming', N'Easy',
     N'C#', N'HTML', N'CSS', N'SQL', N'Option 1'),
    (N'Which SQL command retrieves records?', N'Database', N'Easy',
     N'INSERT', N'UPDATE', N'SELECT', N'DELETE', N'Option 3');
END;
GO
