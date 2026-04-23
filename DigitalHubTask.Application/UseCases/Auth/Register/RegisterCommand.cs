using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Auth.Register
{
    public class RegisterCommand : ICommand<RegisterCommandResponse>
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
