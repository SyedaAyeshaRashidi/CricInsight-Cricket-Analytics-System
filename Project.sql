 CREATE DATABASE CricInsight;
GO

USE CricInsight;
GO
--Teams
CREATE TABLE Teams (
    TeamId   INT IDENTITY(1,1) PRIMARY KEY,
    TeamName VARCHAR(100) NOT NULL,
    TeamCode VARCHAR(5)   NOT NULL
);
--Players
CREATE TABLE Players (
    PlayerId   INT IDENTITY(1,1) PRIMARY KEY,
    PlayerName VARCHAR(100) NOT NULL,
    Role       VARCHAR(50),  
    TeamId     INT FOREIGN KEY REFERENCES Teams(TeamId),
    BattingStyle  VARCHAR(20),
    BowlingStyle  VARCHAR(50),
    DateOfBirth   DATE,
    TotalMatches  INT,
    Runs          INT,
    Balls         INT,
    Outs          INT,
    Centuries     INT,
    HalfCenturies INT,
    HighestScore  INT,
    BattingAvg    DECIMAL(5,2),
    StrikeRate    DECIMAL(5,2),
    Wickets       INT,
    Overs         DECIMAL(5,1),
    BowlRuns      INT,
    Economy       DECIMAL(5,2),
    BowlingAvg    DECIMAL(5,2),
    BestFigures   VARCHAR(10)
    );
    --Matches
    CREATE TABLE Matches (
    MatchId     INT IDENTITY(1,1) PRIMARY KEY,
    Team1Id     INT FOREIGN KEY REFERENCES Teams(TeamId),
    Team2Id     INT FOREIGN KEY REFERENCES Teams(TeamId),
    MatchDate   DATE,
    Venue       VARCHAR(150),
    WinnerTeamId INT FOREIGN KEY REFERENCES Teams(TeamId),
    Format NVARCHAR(10)
    );


Select * From Teams

Select * From Players

Select * From Matches


--Dashboard

SELECT COUNT(*) AS TotalPlayers 
FROM Players;

SELECT COUNT(*) AS TotalMatches 
FROM Matches;

SELECT ISNULL(SUM(Runs), 0) AS TotalRuns 
FROM Players;

SELECT ISNULL(SUM(Wickets), 0) AS TotalWickets 
FROM Players;

SELECT TOP 5
    p.PlayerName,
    t.TeamName,
    p.Runs AS TotalRuns
FROM Players p
JOIN Teams t ON p.TeamId = t.TeamId
ORDER BY p.Runs DESC;

SELECT TOP 5
    t1.TeamName AS Team1,
    t2.TeamName AS Team2,
    m.MatchDate,
    m.Venue,
    m.Format
FROM Matches m
JOIN Teams t1 ON m.Team1Id = t1.TeamId
JOIN Teams t2 ON m.Team2Id = t2.TeamId
WHERE m.MatchDate >= CAST(GETDATE() AS DATE)
ORDER BY m.MatchDate ASC;

--Admins
CREATE TABLE Admins (
    AdminId  INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL,
    Password VARCHAR(50) NOT NULL
);

INSERT INTO Admins (Username, Password) 
VALUES ('admin', 'admin123#'),
('admin1', 'admin1234#');

Select * FROM Admins

--SELECT PlayerName, Runs
--FROM Players
--WHERE Runs > (
  --  SELECT AVG(Runs) 
    --FROM Players
  --  WHERE Runs IS NOT NULL
--)
--ORDER BY Runs DESC;

Select p.PlayerName,
       p.Runs,
       p.Wickets,
       p.Role,
       t.TeamName FROM Players p
      JOIN Teams t on p.TeamID= t.TeamId
      -- WHERE Role = 'Bowler'
      Order by p.Role
