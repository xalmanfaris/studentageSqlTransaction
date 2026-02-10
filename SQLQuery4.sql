
CREATE PROCEDURE GetAllStudents
AS
BEGIN
    SELECT StudentID, FirstName, LastName, Age FROM Students;
END;


CREATE PROCEDURE GetStudentByID
    @StudentID INT
AS
BEGIN
    SELECT FirstName, LastName, Age FROM Students WHERE StudentID = @StudentID;
END;


CREATE PROCEDURE InsertStudent
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Age INT,
    @NewStudentID INT OUTPUT
AS
BEGIN
    INSERT INTO Students (FirstName, LastName, Age)
    VALUES (@FirstName, @LastName, @Age);

    SET @NewStudentID = SCOPE_IDENTITY();
END;

CREATE PROCEDURE UpdateStudent
    @StudentID INT,
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Age INT
AS
BEGIN
    UPDATE Students
    SET FirstName = @FirstName, LastName = @LastName, Age = @Age
    WHERE StudentID = @StudentID;
END;

CREATE PROCEDURE DeleteStudent
    @StudentID INT
AS
BEGIN
    DELETE FROM Students WHERE StudentID = @StudentID;
END;
