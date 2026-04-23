using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Courses.EnrollCourse
{
    public class EnrollCourseCommand : ICommand<EnrollCourseCommandResponse>
    {
        public Guid CourseId { get; set; }
    }
}
