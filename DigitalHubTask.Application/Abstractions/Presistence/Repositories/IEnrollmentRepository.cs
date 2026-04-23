using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments;
using DigitalHubTask.Domian.Models.Enrollments;

namespace DigitalHubTask.Application.Abstractions.Presistence.Repositories
{
    public interface IEnrollmentRepository : IRepository<Enrollment, Guid>
    {
        Task<PaginatedResponse<EnrolledCourseResponse>> GetStudentEnrollmentsPaginated(
            string? studentId,
            string? searchTerm,
            int? pageNumber,
            int? pageSize,
            CancellationToken cancellationToken = default);
    }
}
