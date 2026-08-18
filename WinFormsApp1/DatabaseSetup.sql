-- ============================================================
-- Campus One Digital Academy – Database Setup Script
-- Run this in SQL Server Management Studio (SSMS)
-- ============================================================

-- 1. Create the Student database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'Student')
BEGIN
    CREATE DATABASE Student;
END
GO

USE Student;
GO

-- 2. Create the Logins table (for multi-user support)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Logins' AND xtype='U')
BEGIN
    CREATE TABLE Logins (
        id       INT IDENTITY(1,1) PRIMARY KEY,
        username VARCHAR(50) NOT NULL UNIQUE,
        password VARCHAR(100) NOT NULL
    );

    -- Insert default admin account
    INSERT INTO Logins (username, password)
    VALUES ('Admin', 'Campusone@123');
END
GO

-- 3. Create the Registration table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Registration' AND xtype='U')
BEGIN
    CREATE TABLE Registration (
        regNo       INT IDENTITY(1,1) PRIMARY KEY,
        firstName   VARCHAR(50)  NOT NULL,
        lastName    VARCHAR(50)  NOT NULL,
        dateOfBirth DATETIME     NOT NULL,
        gender      VARCHAR(50)  NOT NULL,
        address     VARCHAR(255) NOT NULL,
        email       VARCHAR(50)  NOT NULL,
        mobilePhone BIGINT       NOT NULL,
        homePhone   BIGINT       NULL,
        parentName  VARCHAR(50)  NOT NULL,
        nic         VARCHAR(50)  NOT NULL,
        contactNo   BIGINT       NOT NULL
    );
END
GO

PRINT 'Database setup completed successfully!';
GO
