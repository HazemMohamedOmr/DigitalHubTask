using FluentValidation;

namespace DigitalHubTask.Application.UseCases.Courses.EnrollCourse
{
    public class EnrollCourseCommandValidator : AbstractValidator<EnrollCourseCommand>
    {
        public EnrollCourseCommandValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.");
        }
    }
}
