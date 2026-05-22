public class EnrollmentService
{
  public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
{
    if (student is null)
    {
        throw new ArgumentNullException(nameof(student), "Student cannot be null.");
    }

    if (course is null)
    {
        throw new ArgumentNullException(nameof(course), "Course cannot be null.");
    }

    if (course.Capacity <= 0)
    {
        throw new InvalidOperationException($"{course.Title} is at full capacity.");
    }

    return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
}

    
    }
    





    


   