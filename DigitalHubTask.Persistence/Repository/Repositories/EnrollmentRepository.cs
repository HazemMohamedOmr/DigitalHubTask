using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.Courses.GetCourses;
using DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments;
using DigitalHubTask.Domian.Models.Enrollments;
using DigitalHubTask.Persistence.Extensions;
using DigitalHubTask.Presistence.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalHubTask.Presistence.Repository.Repositories
{
    public class EnrollmentRepository : BaseRepository<Enrollment, Guid>, IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PaginatedResponse<EnrolledCourseResponse>> GetStudentEnrollmentsPaginated(
            string? studentId,
            string? searchTerm,
            int? pageNumber,
            int? pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(e => e.Course!.Name.Contains(searchTerm) || e.Course!.Code.Contains(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);

            var page = pageNumber ?? 1;
            var size = pageSize ?? 10;

            var pagedData = await query
                .AsNoTracking()
                .OrderByDescending(e => e.CreatedAt)
                .ToPaginatedListAsync((int)pageNumber!, (int)pageSize!, cancellationToken);

            var items = pagedData.Items.Select(e => new EnrolledCourseResponse
            {
                EnrollmentId = e.Id,
                CourseId = e.CourseId,
                CourseName = e.Course!.Name,
                CourseCode = e.Course!.Code,
                EnrolledAt = e.CreatedAt
            }).ToList();

            return new PaginatedResponse<EnrolledCourseResponse>
            {
                Items = items,
                PageNumber = page,
                PageSize = size,
                TotalCount = totalCount,
            };
        }
    }
}
