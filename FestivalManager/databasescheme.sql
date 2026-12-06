USE master;
GO
IF DB_ID('FestivalManagerDB') IS NOT NULL
BEGIN
    ALTER DATABASE FestivalManagerDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FestivalManagerDB;
END
GO
CREATE DATABASE FestivalManagerDB;
GO
USE FestivalManagerDB;
GO

CREATE TABLE PersonRoles (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(50)  NOT NULL UNIQUE,
    Description NVARCHAR(255) NULL
);

CREATE TABLE People (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Telephone VARCHAR(20)   NOT NULL,
    Email     VARCHAR(100)  NOT NULL,
    RoleId    INT           NOT NULL,
    CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_People_CreatedAt DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2     NULL,
    IsDeleted BIT           NOT NULL CONSTRAINT DF_People_IsDeleted DEFAULT 0,
    DeletedAt DATETIME2     NULL,
    CONSTRAINT UQ_People_Email UNIQUE (Email),
    CONSTRAINT FK_People_PersonRoles FOREIGN KEY (RoleId) REFERENCES PersonRoles(Id)
);

CREATE TABLE Performers (
    PersonId INT PRIMARY KEY,
    Fee      DECIMAL(14,2) NOT NULL,
    CONSTRAINT FK_Performers_People FOREIGN KEY (PersonId) REFERENCES People(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Performers_Fee CHECK (Fee > 0)
);

CREATE TABLE Crews (
    PersonId       INT PRIMARY KEY,
    HourlyRate     DECIMAL(10,2) NOT NULL,
    EmploymentType VARCHAR(10)  NOT NULL,
    WeeklyHours    INT          NOT NULL,
    CONSTRAINT FK_Crews_People FOREIGN KEY (PersonId) REFERENCES People(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Crews_HourlyRate CHECK (HourlyRate >= 0),
    CONSTRAINT CK_Crews_EmploymentType CHECK (EmploymentType IN ('FullTime', 'PartTime')),
    CONSTRAINT CK_Crews_WeeklyHours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    )
);

CREATE TABLE Vendors (
    PersonId INT PRIMARY KEY,
    CONSTRAINT FK_Vendors_People FOREIGN KEY (PersonId) REFERENCES People(Id) ON DELETE CASCADE
);

CREATE TABLE Genres (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE PerformerGenres (
    PersonId INT NOT NULL,
    GenreId  INT NOT NULL,
    CONSTRAINT PK_PerformerGenres PRIMARY KEY (PersonId, GenreId),
    CONSTRAINT FK_PerformerGenres_Performers FOREIGN KEY (PersonId) REFERENCES Performers(PersonId) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenres_Genres FOREIGN KEY (GenreId) REFERENCES Genres(Id)
);

CREATE TABLE Categories (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE VendorCategories (
    PersonId   INT NOT NULL,
    CategoryId INT NOT NULL,
    CONSTRAINT PK_VendorCategories PRIMARY KEY (PersonId, CategoryId),
    CONSTRAINT FK_VendorCategories_Vendors FOREIGN KEY (PersonId) REFERENCES Vendors(PersonId) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategories_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);
GO

