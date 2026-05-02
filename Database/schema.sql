-- Societies Management System - Database Schema

CREATE DATABASE SocietiesManagementSystem;
GO

USE SocietiesManagementSystem;
GO

-- Users Table
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) CHECK (Role IN ('Admin', 'Student', 'SocietyHead')) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Societies Table
CREATE TABLE Societies (
    SocietyID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) UNIQUE NOT NULL,
    Description NVARCHAR(MAX),
    HeadID INT FOREIGN KEY REFERENCES Users(UserID),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Approved', 'Suspended')) DEFAULT 'Pending',
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Memberships Table
CREATE TABLE Memberships (
    MembershipID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Approved', 'Rejected')) DEFAULT 'Pending',
    AppliedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_User_Society UNIQUE (UserID, SocietyID)
);

-- Events Table
CREATE TABLE Events (
    EventID INT IDENTITY(1,1) PRIMARY KEY,
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX),
    EventDate DATETIME NOT NULL,
    Location NVARCHAR(200),
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'Approved', 'Canceled')) DEFAULT 'Pending',
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Event Registrations Table
CREATE TABLE EventRegistrations (
    RegistrationID INT IDENTITY(1,1) PRIMARY KEY,
    EventID INT FOREIGN KEY REFERENCES Events(EventID),
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    RegistrationDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Event_User UNIQUE (EventID, UserID)
);

-- Tasks Table
CREATE TABLE Tasks (
    TaskID INT IDENTITY(1,1) PRIMARY KEY,
    SocietyID INT FOREIGN KEY REFERENCES Societies(SocietyID),
    AssignedToID INT FOREIGN KEY REFERENCES Users(UserID),
    Description NVARCHAR(MAX) NOT NULL,
    DueDate DATETIME,
    Status NVARCHAR(20) CHECK (Status IN ('Pending', 'InProgress', 'Completed')) DEFAULT 'Pending'
);

-- Insert Default Admin
INSERT INTO Users (FullName, Email, PasswordHash, Role) 
VALUES ('System Admin', 'admin@university.edu', 'admin123', 'Admin');
GO
