CREATE DATABASE StudentDB;
USE StudentDB;

-- USER TABLE
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL   -- 'Invigilator' or 'Student'
);

-- STUDENT TABLE
CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RollNumber AS RIGHT('00000' + CAST(Id AS VARCHAR(5)), 5) PERSISTED,
    Name NVARCHAR(30) NOT NULL,
    Maths INT CHECK (Maths BETWEEN 1 AND 100),
    Physics INT CHECK (Physics BETWEEN 1 AND 100),
    Chemistry INT CHECK (Chemistry BETWEEN 1 AND 100),
    English INT CHECK (English BETWEEN 1 AND 100),
    Programming INT CHECK (Programming BETWEEN 1 AND 100),
    IsActive BIT DEFAULT 1
);

-- SAMPLE USERS
INSERT INTO Users (Username, Password, Role)
VALUES ('Invigilator', 'Invigilator@123', 'Invigilator'),
       ('Student', 'Student@123', 'Student');
INSERT INTO Users (Username, Password, Role)
VALUES ('Bhuvana', 'Bhuvana@123', 'Student');

-- STORED PROCEDURES
CREATE PROCEDURE sp_GetAllStudents
AS
BEGIN
    SELECT * FROM Students WHERE IsActive = 1;
END;

CREATE PROCEDURE sp_GetStudentByRollNo
    @RollNumber NVARCHAR(5)
AS
BEGIN
    SELECT * FROM Students WHERE RollNumber = @RollNumber AND IsActive = 1;
END;


CREATE PROCEDURE sp_AddStudent
    @Name NVARCHAR(30),
    @Maths INT,
    @Physics INT,
    @Chemistry INT,
    @English INT,
    @Programming INT
AS
BEGIN
    INSERT INTO Students (Name, Maths, Physics, Chemistry, English, Programming)
    VALUES (@Name, @Maths, @Physics, @Chemistry, @English, @Programming);
END;


CREATE PROCEDURE sp_UpdateStudent
    @Id INT,
    @Maths INT,
    @Physics INT,
    @Chemistry INT,
    @English INT,
    @Programming INT
AS
BEGIN
    UPDATE Students
    SET Maths = @Maths,
        Physics = @Physics,
        Chemistry = @Chemistry,
        English = @English,
        Programming = @Programming
    WHERE Id = @Id;
END;

CREATE PROCEDURE sp_DeleteStudent
    @Id INT
AS
BEGIN
    UPDATE Students SET IsActive = 0 WHERE Id = @Id;
END;

-- Check their RollNumber
SELECT * FROM Students;

-- Add new users matching RollNumbers
INSERT INTO Users (Username, Password, Role) VALUES
('00005', 'Mary@123', 'Student'),
('00006', 'Jayasekar@123', 'Student'),
('00008', 'Bhuvana@123', 'Student'),
('00009', 'Arjun@123', 'Student'),
('00010', 'Ragini@123', 'Student'),
('00011', 'Bhuvana@123', 'Student'),
('00012', 'Mohan@123', 'Student');

SELECT RollNumber, Name FROM Students;



