using FluentValidation;

namespace DigitalHubTask.Application.UseCases.Auth.RefreshTokens
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("RefreshToken is required!")
                .MaximumLength(64).WithMessage("RefreshToken must not exceed 64 characters.");
        }
    }
}
