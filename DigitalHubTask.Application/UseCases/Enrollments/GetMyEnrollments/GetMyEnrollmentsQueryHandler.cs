using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments
{
    public class GetMyEnrollmentsQueryHandler : IQueryHandler<GetMyEnrollmentsQuery, GetMyEnrollmentsQueryResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public GetMyEnrollmentsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<GetMyEnrollmentsQueryResponse>> Handle(GetMyEnrollmentsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var studentId = _currentUserService.UserId;

                var result = await _unitOfWork.Enrollments.GetStudentEnrollmentsPaginated(
                    studentId,
                    query.SearchTerm,
                    query.pageNumber,
                    query.pageSize,
                    cancellationToken);

                return new GetMyEnrollmentsQueryResponse
                {
                    Items = result.Items,
                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalCount = result.TotalCount,
                };
            }
            catch (Exception ex)
            {
                return Result.Failure<GetMyEnrollmentsQueryResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
