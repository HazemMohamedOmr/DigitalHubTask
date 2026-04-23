using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Courses.CreateCourse
{
    public class CreateCourseCommand : ICommand<CreateCourseCommandResponse>
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }
}
