using FluentValidation;

namespace DigitalHubTask.Application.UseCases.Auth.Logout
{
    public class LogoutCommandVlalidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandVlalidator()
        {
        }
    }
}
