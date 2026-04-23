using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.DTOs;
using DigitalHubTask.Domian.Models.Courses;
using MediatR;
using System.Text.Json;

namespace DigitalHubTask.Application.Events.CourseEnrolledEvent
{
    public class CourseEnrolledDomainEventHandler(IBackgroundJobService backgroundJobService)
        : INotificationHandler<CourseEnrolledDomainEvent>
    {
        public Task Handle(CourseEnrolledDomainEvent notification, CancellationToken cancellationToken)
        {
            var metaData = JsonSerializer.Serialize(new
            {
                courseId = notification.CourseId,
                courseName = notification.CourseName,
                courseCode = notification.CourseCode,
                studentId = notification.StudentId,
                studentName = notification.StudentName,
            });

            var entry = new AuditLogEntry(
                UserId: notification.StudentId,
                Action: "CREATE",
                ActionName: "EnrollCourse",
                EntityName: "Enrollment",
                EntityId: notification.EnrollmentId.ToString(),
                MetaData: metaData,
                OccurredAt: notification.OccurredAt
            );

            backgroundJobService.Enqueue<IAuditLogJobService>(x => x.ProcessAsync(entry));

            return Task.CompletedTask;
        }
    }
}
