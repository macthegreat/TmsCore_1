// code with no indication of nullable
/*
string region = null;
Console.WriteLine(region.ToUpper());
*/
// this code will fix the above issue 
string? region= null;
string? upperRegion=region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null-coalescing operator
string displayRegion=region??"Unassigned";
Console.WriteLine($"region (coalestring):{displayRegion}");

region??="Addis Ababa";
Console.WriteLine($"Region (coalscade):{region}");
string StudentName="Abebe";
string studentid="STu-001";
int enrollmentCount=3;
decimal grandAmount=1999.99m;
DateTime enrolledAt= DateTime.UtcNow;
string? campusRegion=null;

Console.WriteLine($"student {StudentName} {studentid}");
Console.WriteLine($"course:{enrollmentCount}");
Console.WriteLine($"Grant:{grandAmount}");
Console.WriteLine($"Enrolled at : {enrolledAt}");
Console.WriteLine($"campus:{campusRegion??"not assigned yet"}");

//exersise 2 on double and decimal
//working with double
double grantPerStudent=1999.99;
double totalAllocation=grantPerStudent*100_000;
Console.WriteLine($"total allocation per student: {totalAllocation}");

//working with decimal
decimal GPS=1999.99m;
decimal totalAllocationDec=GPS*100_000;
Console.WriteLine($"totalAllocationDec:{totalAllocationDec}");


// data pipeline Exercisse 3
//enrollment.CourseCode = null;
var enrollment = new EnrollmentRecord(
    "STU-001",
    "CS-401",
    DateTime.UtcNow
);

Console.WriteLine(enrollment);

// This will fail if uncommented
// enrollment.CourseCode = "HACKED";

var corrected = enrollment with
{
    CourseCode = "CS-402"
};

Console.WriteLine(corrected);

var duplicate = new EnrollmentRecord(
    "STU-001",
    "CS-401",
    enrollment.EnrolledAt
);

Console.WriteLine($"Same data? {enrollment == duplicate}");

// test the course class

var course = new Course
{
    Code = "CS-401",
    Title = "Advanced C#",
    Capacity = 30
};

Console.WriteLine(
    $"Course: {course.Title} (Capacity: {course.Capacity})"
);

try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}


//test student class
var s = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};

Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

//create grade report

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");

    foreach (var item in assessments)
    {
        Console.WriteLine(
            $"{item.Title}: {item.CalculateGrade():F2}%"
        );
    }
}

IGradable[] cohortAssessments =
[
    new Quiz
    {
        Title = "C# Basics",
        CorrectAnswers = 18,
        TotalQuestions = 20
    },

    new LabAssignment
    {
        Title = "Registration API",
        FunctionalityScore = 90m,
        CodeQualityScore = 85m
    }
];

PrintGradeReport(cohortAssessments);


//grouped by using switch



// ... elsewhere ...
List<Student> students = new()
{
    new Student { Id = "S1", Name = "Abeba", GPA = 3.8m },
    // other students with Id set
};

var grouped = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "High Achiever",
    >= 2.0m => "Average",
    _ => "Needs Improvement"
});

foreach (var group in grouped)
{
    Console.WriteLine($"\n{group.Key}: ({group.Count()} students)");
    foreach (var student in group.OrderByDescending(s => s.GPA))
    {
        Console.WriteLine($"{student.Name}: {student.GPA}");
    }
}

// 

var service = new EnrollmentService();
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m }; var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 }; var result = service.ProcessRegistration(validStudent, validCourse); Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");
// Test 2: Null student should throw
try
{
service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex) {
Console.WriteLine($"Guard caught: {ex.ParamName}");
}
// Test 3: Full course should throw
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 }; fullCourse.EnrolledCount = 1;
try
{
service.ProcessRegistration(validStudent, fullCourse); }
catch (InvalidOperationException ex) {
Console.WriteLine($"Business rule: {ex.Message}");
    }

// list of students
List<Student> student1 = [ 
    new Student { Id = "S1", Name = "Abeba", GPA = 3.8m },
    new Student { Id = "S2", Name = "Biruk", GPA = 3.2m },
    new Student { Id = "S3", Name = "Chala", GPA = 3.9m },
    new Student { Id = "S4", Name = "Desta", GPA = 2.8m },
    new Student { Id = "S5", Name = "Elena", GPA = 3.6m },
    new Student { Id = "S6", Name = "Feven", GPA = 3.1m },
    new Student { Id = "S7", Name = "Girma", GPA = 3.4m },
    new Student { Id = "S8", Name = "Hana", GPA = 3.7m }
];

var Honors= student1.Where(s => s.GPA >=3.5m);

foreach(var st in Honors)
{
    Console.WriteLine($"Honor Student: {st.Name} with GPA: {st.GPA}");
}
var ranked = student1.OrderByDescending(s => s.GPA).Select((s, index) => new { Rank = index + 1, Student = s });
//var ranked = student1.OrderByDescending(s => s.GPA).Select((s, index) => new { Rank = index + 1, Student = s });
foreach (var entry in ranked)
{
    Console.WriteLine($"Rank {entry.Rank}: {entry.Student.Name} with GPA: {entry.Student.GPA}");
}

// Use LINQ to calculate the average GPA across all students.

decimal Average = student1.Average(s => s.GPA);
Console.WriteLine($"AverageGPA:{Average:F2}");

// grouping by standing

var grouppy=student1.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.0m => "Good Standing",
    _ => "Academic Warning"
} );

Console.WriteLine($"\n Academic report");
foreach(var gr in grouppy)
{
    Console.WriteLine($"\n{gr.Key} : {gr.Count()}");

}
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses=[..backendCourses,..frontendCourses];
Console.WriteLine($"{string.Join(", ", allCourses)}");
    


    






