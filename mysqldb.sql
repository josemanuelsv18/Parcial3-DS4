-- Script MySQL para la Oficina de Pasaportes
-- Equivalente al script SQL Server `db.sql`, adaptado a MySQL

DROP DATABASE IF EXISTS `PassportOffice`;
CREATE DATABASE `PassportOffice` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `PassportOffice`;

-- Tabla: Workers (usuarios/trabajadores)
CREATE TABLE `Workers` (
	`WorkerID` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	`Username` VARCHAR(100) NOT NULL UNIQUE,
	`PasswordHash` CHAR(64) NOT NULL,
	`FullName` VARCHAR(200) NOT NULL,
	`CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`LastLogin` DATETIME NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX `IX_Workers_Username` ON `Workers` (`Username`);

-- Tabla: Passports (datos personales y estado)
CREATE TABLE `Passports` (
	`PassportID` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	`PassportNumber` VARCHAR(50) NOT NULL UNIQUE,
	`FirstName` VARCHAR(100) NOT NULL,
	`LastName` VARCHAR(100) NOT NULL,
	`Nationality` VARCHAR(100) NOT NULL,
	`DateOfBirth` DATE NOT NULL,
	`PlaceOfBirth` VARCHAR(200) NULL,
	`Gender` CHAR(1) NULL,
	`IssueDate` DATE NULL,
	`ExpiryDate` DATE NULL,
	`Status` VARCHAR(50) NOT NULL DEFAULT 'Active',
	`CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	CONSTRAINT `CK_Passports_Gender` CHECK (`Gender` IN ('M','F','O')),
	CONSTRAINT `CK_Passports_Dates` CHECK (`IssueDate` IS NULL OR `ExpiryDate` IS NULL OR `ExpiryDate` >= `IssueDate`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX `IX_Passports_PassportNumber` ON `Passports` (`PassportNumber`);

-- Tabla: Tramites (relaciona pasaporte con trabajador)
CREATE TABLE `Tramites` (
	`TramiteID` INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
	`PassportID` INT NOT NULL,
	`WorkerID` INT NOT NULL,
	`TramiteType` VARCHAR(50) NOT NULL,
	`SolicitudDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`CompletionDate` DATETIME NULL,
	`Status` VARCHAR(50) NOT NULL DEFAULT 'Pending',
	`Notes` TEXT NULL,
	CONSTRAINT `FK_Tramites_Passports` FOREIGN KEY (`PassportID`) REFERENCES `Passports` (`PassportID`) ON DELETE NO ACTION ON UPDATE CASCADE,
	CONSTRAINT `FK_Tramites_Workers` FOREIGN KEY (`WorkerID`) REFERENCES `Workers` (`WorkerID`) ON DELETE NO ACTION ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE INDEX `IX_Tramites_PassportID` ON `Tramites` (`PassportID`);
CREATE INDEX `IX_Tramites_WorkerID` ON `Tramites` (`WorkerID`);

-- Datos de ejemplo (pruebas)
-- Nota: SHA2 devuelve una cadena hex de 64 caracteres (SHA-256)
INSERT INTO `Workers` (`Username`, `PasswordHash`, `FullName`)
VALUES ('admin', SHA2('ChangeMe123!', 256), 'Administrador Oficina');

SET @AdminID = LAST_INSERT_ID();

INSERT INTO `Passports` (`PassportNumber`, `FirstName`, `LastName`, `Nationality`, `DateOfBirth`, `PlaceOfBirth`, `Gender`, `IssueDate`, `ExpiryDate`, `Status`)
VALUES ('PA1234567', 'Juan', 'Pérez', 'PaísEjemplo', '1988-05-20', 'Ciudad Ejemplo', 'M', '2020-01-15', '2030-01-14', 'Active');

SET @PassportID = LAST_INSERT_ID();

INSERT INTO `Tramites` (`PassportID`, `WorkerID`, `TramiteType`, `SolicitudDate`, `Notes`)
VALUES (@PassportID, @AdminID, 'Renovacion', NOW(), 'Tramite de renovación en proceso');
