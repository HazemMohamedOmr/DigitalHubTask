using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Domian.Models.Courses
{
    public sealed record CourseEnrolledDomainEvent(
        string StudentId,
        string StudentName,
        Guid CourseId,
        string CourseName,
        string CourseCode,
        Guid EnrollmentId,
        DateTime OccurredAt
    ) : IDomainEvent;
}
