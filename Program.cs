using System.Diagnostics;
// code with no indication of nullable

/*
string region = null;
Console.WriteLine(region.ToUpper());
*/
// this code will fix the above issue 
string? region = null;
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// using Null-coalescing operator 
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"region (coalestring):{displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (coalscade):{region}");
string StudentName = "Abebe";
string studentid = "STu-001";
int enrollmentCount = 3;
decimal grandAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"student {StudentName} {studentid}");
Console.WriteLine($"course:{enrollmentCount}");
Console.WriteLine($"Grant:{grandAmount}");
Console.WriteLine($"Enrolled at : {enrolledAt}");
Console.WriteLine($"campus:{campusRegion ?? "not assigned yet"}");

//exersise 2 on double and decimal
//working with double
double grantPerStudent = 1999.99;
double totalAllocation = grantPerStudent * 100_000;
Console.WriteLine($"total allocation per student: {totalAllocation}");

//working with decimal
decimal GPS = 1999.99m;
decimal totalAllocationDec = GPS * 100_000;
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


List<Student> students = new()
{
    new Student { Id = "S1", Name = "Abeba", GPA = 3.8m },
    new Student{Id = "S2", Name = "nati", GPA = 1.6m },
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
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");
// Test 2: Null student should throw
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught: {ex.ParamName}");
}
// Test 3: Full course should throw
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 }; fullCourse.EnrolledCount = 1;
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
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

var Honors = student1.Where(s => s.GPA >= 3.5m);

foreach (var st in Honors)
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

var grouppy = student1.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.0m => "Good Standing",
    _ => "Academic Warning"
});

Console.WriteLine($"\n Academic report");
foreach (var gr in grouppy)
{
    Console.WriteLine($"\n{gr.Key} : {gr.Count()}");

}
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];
string[] allCourses = [.. backendCourses, .. frontendCourses,];
Console.WriteLine($"{string.Join(", ", allCourses)}");


// async programming with Task and async/await
// THE WRONG WAY: Blocking with Thread.Sleep
var sw = Stopwatch.StartNew(); for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300); // Thread is HELD for 300ms cannot serve anyone else }
    Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");
    // ASYNC BUT STILL SEQUENTIAL: Thread released, but calls are one-at-a-time
    sw.Restart();
    for (int j = 0; j < 5; j++)
    {
        await Task.Delay(300); // Thread released while waiting but still sequential }
        Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");
        // THE RIGHT WAY: Async parallel all 5 start simultaneously
        sw.Restart();
        var tasks = Enumerable.Range(0, 5).Select(_ => Task.Delay(300)); await Task.WhenAll(tasks);
        Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");


    }
}
// Simulated async data fetch for a student record
async Task<Student> FetchStudentAsync(string id)
{
    Console.WriteLine($" Fetching {id}...");
    await Task.Delay(300); // Simulate database latency 
    return new Student
    {
        Id = id,
        Name = $"Student-{id}",
        Age = 20,
        GPA = id switch
        {
            "S1" => 3.8m,
            "S2" => 2.4m,
            "S3" => 3.5m,
            "S4" => 1.9m,
            "S5" => 3.2m,
            _ => 2.5m

        }
    };
}

// Simulated async data fetch for a course record
async Task<Course> FetchCourseAsync(string code)
{
    Console.WriteLine($" Fetching course {code}..."); await Task.Delay(200); // Simulate database latency 
    return new Course
    {
        Code = code,
        Title = $"Course-{code}",
        Capacity = code switch
        {
            "CRS-101" => 2,
            "CRS-201" => 30,
            "CRS-301" => 15,
            _ => 25
        }
    };

}
// Simulated async registration process
sw.Restart();
// List of student IDs and course codes to fetch
string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];
// Start fetching students and courses concurrently
var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

// Both arrays load concurrently
Student[] students_1 = await Task.WhenAll(studentTasks);
Course[] courses = await Task.WhenAll(courseTasks);

// Now we have all students and courses loaded, we can process registrations or other logic here
Console.WriteLine($"\nLoaded {students_1.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");
foreach (var st in students_1)
{
    Console.WriteLine($" {st.Name} GPA: {st.GPA}");
}


// Simulate processing enrollments with potential exceptions
var enrollCourse = new Course { Code = "CRS-101", Title = "C# Mastery", Capacity = 2 };
var enrollService = new EnrollmentService();

var enrollments = new List<EnrollmentRecord>();

var failures = new List<string>();
sw.Restart();

foreach (var student in students)
{
    try
    {
        var record = enrollService.ProcessRegistration(student, enrollCourse);
        enrollCourse.EnrolledCount++;
        enrollments.Add(record);
        Console.WriteLine($" Enrolled: {student.Name}");
    }
    catch (Exception ex)
    {
        failures.Add($"{student.Name}: {ex.Message}");
        Console.WriteLine($" Rejected: {student.Name} {ex.Message}");
    }
}

// After processing all enrollments, we can log the results
async Task SendConfirmationAsync(Student student)
{
    try
    {
        await Task.Delay(100); // Simulate sending email 
        Console.WriteLine($" Email sent to {student.Name}");
    }
    catch (Exception ex)
    {
        // Log the failure do NOT re-throw.
        // This is intentional fire-and-forget.
        Console.WriteLine($" Email failed for {student.Name}: {ex.Message}");
    }
}
// Send confirmations for successful enrollments
try
{
    var overflowCourse = new Course { Code = "CRS-999", Title = "Overflow Test", Capacity = 0 };
    enrollService.ProcessRegistration(
   new Student { Id = "S99", Name = "Test", Age = 20, GPA = 3.0m },
   overflowCourse
   );
}
catch (CapacityReachedException ex)
{
    Console.WriteLine($"\nDomain exception caught:");
    Console.WriteLine($" Course: {ex.CourseCode}");
    Console.WriteLine($" Message: {ex.Message}");
}

sw.Stop();

// Calculate class average GPA from loaded students
decimal classAverage = students.Count > 0 ? students.Average(s => s.GPA) : 0m;
// Print the final report
Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");
Console.WriteLine($"Total students loaded: {students.Count}");
Console.WriteLine($"Successful enrollments: {enrollments.Count}"); Console.WriteLine($"Failed enrollments: {failures.Count}"); Console.WriteLine($"Class average GPA: {classAverage:F2}"); Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");
if (failures.Count > 0)
{
    Console.WriteLine("\n--- Failure Details ---"); foreach (var failure in failures)
    {
        Console.WriteLine($" {failure}");
    }
}

Console.WriteLine("========================================");