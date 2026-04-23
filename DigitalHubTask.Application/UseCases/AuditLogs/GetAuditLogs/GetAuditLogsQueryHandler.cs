using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs
{
    public class GetAuditLogsQueryHandler : IQueryHandler<GetAuditLogsQuery, GetAuditLogsQueryResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAuditLogsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<GetAuditLogsQueryResponse>> Handle(GetAuditLogsQuery query, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _unitOfWork.AuditLogs.GetCursorPaginatedAsync(
                    query.Cursor,
                    query.SearchTerm,
                    query.pageSize,
                    cancellationToken);

                return new GetAuditLogsQueryResponse
                {
                    Items = result.Items,
                    NextCursor = result.NextCursor,
                    HasMore = result.HasMore,
                    TotalCount = result.TotalCount,
                };
            }
            catch (Exception ex)
            {
                return Result.Failure<GetAuditLogsQueryResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
