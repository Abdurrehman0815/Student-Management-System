IF DB_ID('StudentManagementSystemDb') IS NULL
BEGIN
    CREATE DATABASE StudentManagementSystemDb;
END;
GO

USE StudentManagementSystemDb;
GO

IF OBJECT_ID('Departments', 'U') IS NULL
BEGIN
    CREATE TABLE Departments (
        DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE
    );
END;
GO

IF OBJECT_ID('Students', 'U') IS NULL
BEGIN
    CREATE TABLE Students (
        StudentId INT PRIMARY KEY,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        DateOfBirth DATE NOT NULL,
        DepartmentId INT NOT NULL,
        CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
    );
END;
GO

IF OBJECT_ID('Courses', 'U') IS NULL
BEGIN
    CREATE TABLE Courses (
        CourseId INT IDENTITY(1,1) PRIMARY KEY,
        CourseName NVARCHAR(100) NOT NULL,
        DepartmentId INT NOT NULL,
        CONSTRAINT FK_Courses_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
    );
END;
GO

IF OBJECT_ID('StudentCourses', 'U') IS NULL
BEGIN
    CREATE TABLE StudentCourses (
        StudentId INT NOT NULL,
        CourseId INT NOT NULL,
        Marks DECIMAL(5,2) NULL,
        GradePoint DECIMAL(3,2) NULL,
        CONSTRAINT PK_StudentCourses PRIMARY KEY (StudentId, CourseId),
        CONSTRAINT FK_StudentCourses_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
        CONSTRAINT FK_StudentCourses_Courses FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM Departments)
BEGIN
    INSERT INTO Departments (DepartmentName) VALUES
    ('Computer Science'),
    ('Electrical Engineering'),
    ('Mathematics');
END;
GO

IF NOT EXISTS (SELECT 1 FROM Courses)
BEGIN
    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Database Systems', DepartmentId FROM Departments WHERE DepartmentName = 'Computer Science';

    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Algorithms', DepartmentId FROM Departments WHERE DepartmentName = 'Computer Science';

    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Linear Algebra', DepartmentId FROM Departments WHERE DepartmentName = 'Mathematics';
END;
GO
