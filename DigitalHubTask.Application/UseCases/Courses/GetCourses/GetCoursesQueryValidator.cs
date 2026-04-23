using FluentValidation;

namespace DigitalHubTask.Application.UseCases.Courses.GetCourses
{
    public class GetCoursesQueryValidator : AbstractValidator<GetCoursesQuery>
    {
        public GetCoursesQueryValidator()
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
