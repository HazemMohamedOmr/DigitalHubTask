using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.Courses.GetCourses;
using DigitalHubTask.Domian.Models.Courses;

namespace DigitalHubTask.Application.Abstractions.Presistence.Repositories
{
    public interface ICourseRepository : IRepository<Course, Guid>
    {
        Task<PaginatedResponse<CourseResponse>> GetAllCoursesPagniated(
            string? SearchTerm,
            int? pageNumber,
            int? pageSize,
            CancellationToken cancellationToken = default);
    }
}
