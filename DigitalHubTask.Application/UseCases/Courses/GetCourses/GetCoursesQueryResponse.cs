using DigitalHubTask.Application.Common.Bases;

namespace DigitalHubTask.Application.UseCases.Courses.GetCourses
{
    public class GetCoursesQueryResponse : PaginatedResponse<CourseResponse>
    {
        
    }
    public class CourseResponse
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
