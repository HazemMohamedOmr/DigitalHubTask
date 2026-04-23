namespace DigitalHubTask.Application.UseCases.Courses.EnrollCourse
{
    public class EnrollCourseCommandResponse
    {
        public Guid EnrollmentId { get; set; }
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}
