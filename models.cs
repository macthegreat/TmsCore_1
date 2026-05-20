using Microsoft.VisualBasic;
public record EnrollmentRecords(string StudentId,string CourseCode, DateAndTime EnrolledAt);
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);