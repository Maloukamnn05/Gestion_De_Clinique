SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

DECLARE @EmailChanges TABLE
(
    OldEmail nvarchar(254) NOT NULL PRIMARY KEY,
    NewEmail nvarchar(254) NOT NULL UNIQUE
);

INSERT INTO @EmailChanges (OldEmail, NewEmail)
VALUES
    (N'imane.berrada@clinique.test', N'imane.berrada@clinique.local'),
    (N'hamza.chraibi@clinique.test', N'hamza.chraibi@clinique.local'),
    (N'salma.bennani@clinique.test', N'salma.bennani@clinique.local'),
    (N'aya.mansouri@clinique.test', N'aya.mansouri@clinique.local'),
    (N'omar.fassi@clinique.test', N'omar.fassi@clinique.local');

IF EXISTS
(
    SELECT 1
    FROM dbo.AspNetUsers AS oldUser
    JOIN @EmailChanges AS change ON change.OldEmail = oldUser.Email
    JOIN dbo.AspNetUsers AS newUser ON newUser.Email = change.NewEmail
)
    THROW 51010, 'Une adresse .local est déjà utilisée par un autre compte.', 1;

UPDATE userAccount
SET UserName = change.NewEmail,
    NormalizedUserName = UPPER(change.NewEmail),
    Email = change.NewEmail,
    NormalizedEmail = UPPER(change.NewEmail),
    ConcurrencyStamp = CONVERT(nvarchar(36), NEWID())
FROM dbo.AspNetUsers AS userAccount
JOIN @EmailChanges AS change ON change.OldEmail = userAccount.Email;

UPDATE doctor
SET Email = change.NewEmail
FROM dbo.Doctors AS doctor
JOIN @EmailChanges AS change ON change.OldEmail = doctor.Email;

COMMIT TRANSACTION;
GO

SELECT Email
FROM dbo.AspNetUsers
WHERE Email IN
(
    N'imane.berrada@clinique.local', N'hamza.chraibi@clinique.local',
    N'salma.bennani@clinique.local', N'aya.mansouri@clinique.local',
    N'omar.fassi@clinique.local'
)
ORDER BY Email;
GO
