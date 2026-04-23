using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Courses.GetCourses
{
    public class GetCoursesQuery : IQuery<GetCoursesQueryResponse>
    {
        public string? SearchTerm { get; set; }
        public int? pageNumber { get; set; } = 1;
        public int? pageSize { get; set; } = 10;
    }
}
