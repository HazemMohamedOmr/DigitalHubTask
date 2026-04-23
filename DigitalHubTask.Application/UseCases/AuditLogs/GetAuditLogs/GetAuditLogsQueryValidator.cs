using FluentValidation;

namespace DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs
{
    public class GetAuditLogsQueryValidator : AbstractValidator<GetAuditLogsQuery>
    {
        public GetAuditLogsQueryValidator()
        {
            RuleFor(x => x.pageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.")
                .When(x => x.pageSize.HasValue);
        }
    }
}
