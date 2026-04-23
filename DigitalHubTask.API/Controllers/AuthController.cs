using DigitalHubTask.API.Extensions;
using DigitalHubTask.API.Infrastructure;
using DigitalHubTask.Application.UseCases.Auth.Login;
using DigitalHubTask.Application.UseCases.Auth.Logout;
using DigitalHubTask.Application.UseCases.Auth.RefreshTokens;
using DigitalHubTask.Application.UseCases.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DigitalHubTask.API.Controllers
{
    [ApiExplorerSettings(GroupName = "DigitalHubTask")]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("Login")]
        [EnableRateLimiting("auth")]
        public async Task<ActionResult<LoginCommandResponse>> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }
        [HttpPost("RefreshToken")]
        [EnableRateLimiting("auth")]
        public async Task<ActionResult<RefreshTokenCommandResponse>> RefreshToken(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }

        [HttpPost("Logout")]
        [Authorize]
        [DisableRateLimiting]
        public async Task<ActionResult> Logout(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new LogoutCommand(), cancellationToken);
            return result.Match(() => Ok(), CustomResults.ProblemNonGeneric);
        }
        [HttpPost("Register")]
        [EnableRateLimiting("auth")]
        public async Task<ActionResult<RegisterCommandResponse>> Register(RegisterCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }
    }
}
