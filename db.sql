CREATE DATABASE [PassportOffice];
GO

USE [PassportOffice];
GO

-- Tabla: Workers (usuarios/trabajadores)
CREATE TABLE Workers (
    WorkerID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(64) NOT NULL,
    FullName VARCHAR(200) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT SYSUTCDATETIME(),
    LastLogin DATETIME NULL
);
GO


-- Tabla: Passports (datos personales y estado)
CREATE TABLE Passports (
    PassportID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PassportNumber VARCHAR(50) NOT NULL UNIQUE,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Nationality VARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    PlaceOfBirth VARCHAR(200) NULL,
    Gender CHAR(1) NULL CHECK (Gender IN ('M','F','O')),
    IssueDate DATE NULL,
    ExpiryDate DATE NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT('Active'), -- Active, Expired, Revoked, Lost
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Passports_Dates CHECK (IssueDate IS NULL OR ExpiryDate IS NULL OR ExpiryDate >= IssueDate)
);
GO

-- Tabla: Tramites (relaciona pasaporte con trabajador)
CREATE TABLE Tramites (
    TramiteID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PassportID INT NOT NULL,
    WorkerID INT NOT NULL,
    TramiteType VARCHAR(50) NOT NULL, -- Ej: Nuevo, Renovacion, CambioDatos, Perdida, Reemplazo
    SolicitudDate DATETIME NOT NULL DEFAULT SYSUTCDATETIME(),
    Notes VARCHAR(MAX) NULL
);
GO