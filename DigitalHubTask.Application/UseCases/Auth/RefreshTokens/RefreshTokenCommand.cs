using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Auth.RefreshTokens
{
    public class RefreshTokenCommand : ICommand<RefreshTokenCommandResponse>
    {
        public string? RefreshToken { get; set; }
    }
}
