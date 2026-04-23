using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Auth.Login
{
    public class LoginCommand : ICommand<LoginCommandResponse>
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
