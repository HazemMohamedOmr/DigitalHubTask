using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.Courses.GetCourses;
using DigitalHubTask.Domian.Models.Courses;
using DigitalHubTask.Persistence.Extensions;
using DigitalHubTask.Presistence.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalHubTask.Presistence.Repository.Repositories
{
    public class CourseRepository : BaseRepository<Course, Guid>, ICourseRepository
    {
        private readonly ApplicationDbContext _context;
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<PaginatedResponse<CourseResponse>> GetAllCoursesPagniated(
            string? SearchTerm,
            int? pageNumber,
            int? pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Courses.AsQueryable();

            query = query.Where(p =>
                string.IsNullOrEmpty(SearchTerm) || EF.Functions.Like(p.Name, $"%{SearchTerm}%"));

             query = query.OrderByDescending(p => p.CreatedAt);

            var pagedData = await query
                .AsNoTracking()
                .ToPaginatedListAsync((int)pageNumber!, (int)pageSize!, cancellationToken);

            var dtos = pagedData.Items.Select(p => new CourseResponse
            {
                Id = p.Id,
                Code = p.Code,
                Description = p.Description,
                Name = p.Name
            }).ToList();

            return new PaginatedResponse<CourseResponse>
            {
                Items = dtos,
                PageNumber = pagedData.PageNumber,
                PageSize = pagedData.PageSize,
                TotalCount = pagedData.TotalCount
            };
        }
    }
}
