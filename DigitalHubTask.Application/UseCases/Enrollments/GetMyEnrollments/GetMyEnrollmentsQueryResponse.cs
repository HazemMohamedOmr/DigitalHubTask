using DigitalHubTask.Application.Common.Bases;

namespace DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments
{
    public class GetMyEnrollmentsQueryResponse : PaginatedResponse<EnrolledCourseResponse>
    {
    }

    public class EnrolledCourseResponse
    {
        public Guid EnrollmentId { get; set; }
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}
