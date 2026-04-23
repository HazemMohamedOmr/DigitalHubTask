namespace DigitalHubTask.Application.UseCases.Courses.CreateCourse
{
    public class CreateCourseCommandResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
