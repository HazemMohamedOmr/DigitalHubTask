using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.Courses.GetCourses
{
    public class GetCoursesQueryHandler : IQueryHandler<GetCoursesQuery, GetCoursesQueryResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCoursesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<GetCoursesQueryResponse>> Handle(GetCoursesQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _unitOfWork.Courses.GetAllCoursesPagniated(
                    query.SearchTerm,
                    query.pageNumber,
                    query.pageSize,
                    cancellationToken);

                return new GetCoursesQueryResponse
                {
                    Items = result.Items,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalCount = result.TotalCount
                };
            }
            catch (Exception ex)
            {
                return Result.Failure<GetCoursesQueryResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
