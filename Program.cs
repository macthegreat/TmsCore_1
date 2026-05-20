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
public record Enrollment {
public string StudentId { get; set; } = string.Empty; 
public string CourseCode { get; set; } = string.Empty; 
public DateTime ProcessedAt { get; set; }
}
var enrollment = new EnrollmentRecords("STU-001", "CS-401", DateTime.UtcNow); 
Console.WriteLine(enrollment);

var corrected = enrollment with { CourseCode = "CS-402" }; 
Console.WriteLine(corrected);

var duplicate = new EnrollmentRecords("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}");




