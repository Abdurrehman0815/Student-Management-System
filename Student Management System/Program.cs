using Microsoft.Data.SqlClient;

const string defaultConnectionString = "Server=.\\SQLEXPRESS;Database=StudentManagementSystemDb;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("Student Management System");
Console.WriteLine("Press Enter to use default SQL Server connection string.");
Console.Write($"Connection String [{defaultConnectionString}]: ");
var userConnectionString = Console.ReadLine();
var connectionString = string.IsNullOrWhiteSpace(userConnectionString) ? defaultConnectionString : userConnectionString.Trim();

var db = new StudentDb(connectionString);

try
{
    db.EnsureDatabaseAndSchema();
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to initialize database: {ex.Message}");
    Console.WriteLine("Make sure SQL Server is installed and the connection string points to a valid instance.");
    return;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Create Student");
    Console.WriteLine("2. Show Students");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.WriteLine("5. Add Course to Student");
    Console.WriteLine("6. Insert Marks and Calculate GPA");
    Console.WriteLine("7. Search Student");
    Console.WriteLine("8. View Departments");
    Console.WriteLine("9. Add Department");
    Console.WriteLine("10. View Courses");
    Console.WriteLine("11. Add Course");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
                CreateStudent(db);
                break;
            case "2":
                db.ShowStudents();
                break;
            case "3":
                UpdateStudent(db);
                break;
            case "4":
                DeleteStudent(db);
                break;
            case "5":
                AddCourseToStudent(db);
                break;
            case "6":
                InsertMarksAndCalculateGpa(db);
                break;
            case "7":
                SearchStudent(db);
                break;
            case "8":
                db.ShowDepartments();
                break;
            case "9":
                AddDepartment(db);
                break;
            case "10":
                db.ShowCourses();
                break;
            case "11":
                AddCourse(db);
                break;
            case "0":
                Console.WriteLine("Exiting application.");
                return;
            default:
                Console.WriteLine("Invalid option. Please choose a valid menu item.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void CreateStudent(StudentDb db)
{
    Console.Write("Student ID: ");
    var id = ReadInt();

    Console.Write("First Name: ");
    var firstName = ReadRequiredText();

    Console.Write("Last Name: ");
    var lastName = ReadRequiredText();

    Console.Write("Date of Birth (yyyy-mm-dd): ");
    var dob = ReadDate();

    Console.Write("Department ID: ");
    var departmentId = ReadInt();

    var success = db.CreateStudent(id, firstName, lastName, dob, departmentId);
    Console.WriteLine(success ? "Student created successfully." : "Student creation failed.");
}

static void UpdateStudent(StudentDb db)
{
    Console.Write("Student ID to update: ");
    var id = ReadInt();

    Console.Write("New First Name: ");
    var firstName = ReadRequiredText();

    Console.Write("New Last Name: ");
    var lastName = ReadRequiredText();

    Console.Write("New Date of Birth (yyyy-mm-dd): ");
    var dob = ReadDate();

    Console.Write("New Department ID: ");
    var departmentId = ReadInt();

    var success = db.UpdateStudent(id, firstName, lastName, dob, departmentId);
    Console.WriteLine(success ? "Student updated successfully." : "No matching student found to update.");
}

static void DeleteStudent(StudentDb db)
{
    Console.Write("Student ID to delete: ");
    var id = ReadInt();

    var success = db.DeleteStudent(id);
    Console.WriteLine(success ? "Student deleted successfully." : "No matching student found to delete.");
}

static void AddCourseToStudent(StudentDb db)
{
    Console.Write("Student ID: ");
    var studentId = ReadInt();

    Console.Write("Course ID: ");
    var courseId = ReadInt();

    var success = db.AddCourseToStudent(studentId, courseId);
    Console.WriteLine(success ? "Course assigned successfully." : "Assignment failed (student/course missing, or already assigned).");
}

static void InsertMarksAndCalculateGpa(StudentDb db)
{
    Console.Write("Student ID: ");
    var studentId = ReadInt();

    Console.Write("Course ID: ");
    var courseId = ReadInt();

    Console.Write("Marks (0-100): ");
    var marks = ReadDecimal();

    var success = db.InsertMarks(studentId, courseId, marks);
    if (!success)
    {
        Console.WriteLine("Could not insert marks. Make sure the course is assigned to the student.");
        return;
    }

    var gpa = db.CalculateGpa(studentId);
    Console.WriteLine(gpa is null ? "No GPA available." : $"Updated GPA for student {studentId}: {gpa:F2}");
}

static void SearchStudent(StudentDb db)
{
    Console.Write("Student ID: ");
    var studentId = ReadInt();
    db.SearchStudent(studentId);
}

static void AddDepartment(StudentDb db)
{
    Console.Write("Department Name: ");
    var departmentName = ReadRequiredText();

    var success = db.AddDepartment(departmentName);
    Console.WriteLine(success ? "Department added successfully." : "Department insert failed.");
}

static void AddCourse(StudentDb db)
{
    Console.Write("Course Name: ");
    var courseName = ReadRequiredText();

    Console.Write("Department ID: ");
    var departmentId = ReadInt();

    var success = db.AddCourse(courseName, departmentId);
    Console.WriteLine(success ? "Course added successfully." : "Course insert failed.");
}

static int ReadInt()
{
    while (true)
    {
        if (int.TryParse(Console.ReadLine(), out var value))
        {
            return value;
        }

        Console.Write("Invalid number. Enter again: ");
    }
}

static decimal ReadDecimal()
{
    while (true)
    {
        if (decimal.TryParse(Console.ReadLine(), out var value) && value is >= 0 and <= 100)
        {
            return value;
        }

        Console.Write("Invalid marks. Enter a value between 0 and 100: ");
    }
}

static DateTime ReadDate()
{
    while (true)
    {
        if (DateTime.TryParse(Console.ReadLine(), out var value))
        {
            return value.Date;
        }

        Console.Write("Invalid date. Enter again (yyyy-mm-dd): ");
    }
}

static string ReadRequiredText()
{
    while (true)
    {
        var text = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(text))
        {
            return text.Trim();
        }

        Console.Write("Value cannot be empty. Enter again: ");
    }
}

internal sealed class StudentDb
{
    private readonly string _connectionString;

    public StudentDb(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void EnsureDatabaseAndSchema()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString);
        var databaseName = builder.InitialCatalog;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("Connection string must include a database name.");
        }

        builder.InitialCatalog = "master";
        using (var masterConnection = new SqlConnection(builder.ConnectionString))
        {
            masterConnection.Open();
            using var createDbCmd = new SqlCommand($"IF DB_ID('{databaseName}') IS NULL CREATE DATABASE [{databaseName}]", masterConnection);
            createDbCmd.ExecuteNonQuery();
        }

        using var connection = OpenConnection();
        var schemaSql = @"
IF OBJECT_ID('Departments', 'U') IS NULL
BEGIN
    CREATE TABLE Departments (
        DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE
    );
END;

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

IF OBJECT_ID('Courses', 'U') IS NULL
BEGIN
    CREATE TABLE Courses (
        CourseId INT IDENTITY(1,1) PRIMARY KEY,
        CourseName NVARCHAR(100) NOT NULL,
        DepartmentId INT NOT NULL,
        CONSTRAINT FK_Courses_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
    );
END;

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

IF NOT EXISTS (SELECT 1 FROM Departments)
BEGIN
    INSERT INTO Departments (DepartmentName) VALUES
    ('Computer Science'),
    ('Electrical Engineering'),
    ('Mathematics');
END;

IF NOT EXISTS (SELECT 1 FROM Courses)
BEGIN
    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Database Systems', DepartmentId FROM Departments WHERE DepartmentName = 'Computer Science';

    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Algorithms', DepartmentId FROM Departments WHERE DepartmentName = 'Computer Science';

    INSERT INTO Courses (CourseName, DepartmentId)
    SELECT 'Linear Algebra', DepartmentId FROM Departments WHERE DepartmentName = 'Mathematics';
END;
";

        using var command = new SqlCommand(schemaSql, connection);
        command.ExecuteNonQuery();
    }

    public bool CreateStudent(int studentId, string firstName, string lastName, DateTime dateOfBirth, int departmentId)
    {
        const string sql = @"
INSERT INTO Students (StudentId, FirstName, LastName, DateOfBirth, DepartmentId)
VALUES (@StudentId, @FirstName, @LastName, @DateOfBirth, @DepartmentId);";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        command.Parameters.AddWithValue("@FirstName", firstName);
        command.Parameters.AddWithValue("@LastName", lastName);
        command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
        command.Parameters.AddWithValue("@DepartmentId", departmentId);

        return command.ExecuteNonQuery() == 1;
    }

    public void ShowStudents()
    {
        const string sql = @"
SELECT s.StudentId, s.FirstName, s.LastName, s.DateOfBirth, d.DepartmentName
FROM Students s
JOIN Departments d ON s.DepartmentId = d.DepartmentId
ORDER BY s.StudentId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("No students found.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader.GetInt32(0)}, Name: {reader.GetString(1)} {reader.GetString(2)}, DOB: {reader.GetDateTime(3):yyyy-MM-dd}, Department: {reader.GetString(4)}");
        }
    }

    public bool UpdateStudent(int studentId, string firstName, string lastName, DateTime dateOfBirth, int departmentId)
    {
        const string sql = @"
UPDATE Students
SET FirstName = @FirstName,
    LastName = @LastName,
    DateOfBirth = @DateOfBirth,
    DepartmentId = @DepartmentId
WHERE StudentId = @StudentId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        command.Parameters.AddWithValue("@FirstName", firstName);
        command.Parameters.AddWithValue("@LastName", lastName);
        command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
        command.Parameters.AddWithValue("@DepartmentId", departmentId);

        return command.ExecuteNonQuery() == 1;
    }

    public bool DeleteStudent(int studentId)
    {
        const string sql = "DELETE FROM Students WHERE StudentId = @StudentId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);

        return command.ExecuteNonQuery() == 1;
    }

    public bool AddCourseToStudent(int studentId, int courseId)
    {
        const string sql = @"
IF EXISTS (SELECT 1 FROM Students WHERE StudentId = @StudentId)
   AND EXISTS (SELECT 1 FROM Courses WHERE CourseId = @CourseId)
   AND NOT EXISTS (SELECT 1 FROM StudentCourses WHERE StudentId = @StudentId AND CourseId = @CourseId)
BEGIN
    INSERT INTO StudentCourses (StudentId, CourseId)
    VALUES (@StudentId, @CourseId);
END;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        command.Parameters.AddWithValue("@CourseId", courseId);

        return command.ExecuteNonQuery() == 1;
    }

    public bool InsertMarks(int studentId, int courseId, decimal marks)
    {
        var gradePoint = CalculateGradePoint(marks);

        const string sql = @"
UPDATE StudentCourses
SET Marks = @Marks,
    GradePoint = @GradePoint
WHERE StudentId = @StudentId AND CourseId = @CourseId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);
        command.Parameters.AddWithValue("@CourseId", courseId);
        command.Parameters.AddWithValue("@Marks", marks);
        command.Parameters.AddWithValue("@GradePoint", gradePoint);

        return command.ExecuteNonQuery() == 1;
    }

    public decimal? CalculateGpa(int studentId)
    {
        const string sql = @"
SELECT AVG(CAST(GradePoint AS DECIMAL(4,2)))
FROM StudentCourses
WHERE StudentId = @StudentId AND GradePoint IS NOT NULL;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentId", studentId);

        var result = command.ExecuteScalar();
        if (result is DBNull || result is null)
        {
            return null;
        }

        return Convert.ToDecimal(result);
    }

    public void SearchStudent(int studentId)
    {
        const string studentSql = @"
SELECT s.StudentId, s.FirstName, s.LastName, s.DateOfBirth, d.DepartmentName
FROM Students s
JOIN Departments d ON s.DepartmentId = d.DepartmentId
WHERE s.StudentId = @StudentId;";

        using var connection = OpenConnection();
        using var studentCommand = new SqlCommand(studentSql, connection);
        studentCommand.Parameters.AddWithValue("@StudentId", studentId);

        using var studentReader = studentCommand.ExecuteReader();
        if (!studentReader.Read())
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"ID: {studentReader.GetInt32(0)}");
        Console.WriteLine($"Name: {studentReader.GetString(1)} {studentReader.GetString(2)}");
        Console.WriteLine($"Date of Birth: {studentReader.GetDateTime(3):yyyy-MM-dd}");
        Console.WriteLine($"Department: {studentReader.GetString(4)}");
        studentReader.Close();

        const string coursesSql = @"
SELECT c.CourseId, c.CourseName, sc.Marks, sc.GradePoint
FROM StudentCourses sc
JOIN Courses c ON sc.CourseId = c.CourseId
WHERE sc.StudentId = @StudentId
ORDER BY c.CourseId;";

        using var coursesCommand = new SqlCommand(coursesSql, connection);
        coursesCommand.Parameters.AddWithValue("@StudentId", studentId);
        using var coursesReader = coursesCommand.ExecuteReader();

        Console.WriteLine("Courses:");
        if (!coursesReader.HasRows)
        {
            Console.WriteLine("- No courses assigned.");
        }
        else
        {
            while (coursesReader.Read())
            {
                var marks = coursesReader.IsDBNull(2) ? "N/A" : coursesReader.GetDecimal(2).ToString("F2");
                var gradePoint = coursesReader.IsDBNull(3) ? "N/A" : coursesReader.GetDecimal(3).ToString("F2");
                Console.WriteLine($"- [{coursesReader.GetInt32(0)}] {coursesReader.GetString(1)} | Marks: {marks} | Grade Point: {gradePoint}");
            }
        }

        var gpa = CalculateGpa(studentId);
        Console.WriteLine(gpa is null ? "GPA: N/A" : $"GPA: {gpa:F2}");
    }

    public void ShowCourses()
    {
        const string sql = @"
SELECT c.CourseId, c.CourseName, d.DepartmentName
FROM Courses c
JOIN Departments d ON c.DepartmentId = d.DepartmentId
ORDER BY c.CourseId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("No courses found.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader.GetInt32(0)}, Course: {reader.GetString(1)}, Department: {reader.GetString(2)}");
        }
    }

    public void ShowDepartments()
    {
        const string sql = "SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentId;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("No departments found.");
            return;
        }

        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader.GetInt32(0)}, Name: {reader.GetString(1)}");
        }
    }

    public bool AddDepartment(string departmentName)
    {
        const string sql = @"
IF NOT EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @DepartmentName)
BEGIN
    INSERT INTO Departments (DepartmentName)
    VALUES (@DepartmentName);
END;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DepartmentName", departmentName);

        return command.ExecuteNonQuery() == 1;
    }

    public bool AddCourse(string courseName, int departmentId)
    {
        const string sql = @"
IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentId = @DepartmentId)
BEGIN
    INSERT INTO Courses (CourseName, DepartmentId)
    VALUES (@CourseName, @DepartmentId);
END;";

        using var connection = OpenConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@CourseName", courseName);
        command.Parameters.AddWithValue("@DepartmentId", departmentId);

        return command.ExecuteNonQuery() == 1;
    }

    private SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static decimal CalculateGradePoint(decimal marks)
    {
        if (marks >= 90) return 4.0m;
        if (marks >= 80) return 3.5m;
        if (marks >= 70) return 3.0m;
        if (marks >= 60) return 2.5m;
        if (marks >= 50) return 2.0m;
        return 0.0m;
    }
}
