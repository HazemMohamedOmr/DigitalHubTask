using FluentValidation;

namespace DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments
{
    public class GetMyEnrollmentsQueryValidator : AbstractValidator<GetMyEnrollmentsQuery>
    {
        public GetMyEnrollmentsQueryValidator()
        {
            RuleFor(x => x.pageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("PageNumber must be at least 1.")
                .When(x => x.pageNumber.HasValue);

            RuleFor(x => x.pageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100.")
                .When(x => x.pageSize.HasValue);
        }
    }
}
