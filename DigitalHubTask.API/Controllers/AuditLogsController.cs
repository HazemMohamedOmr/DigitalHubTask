using DigitalHubTask.API.Extensions;
using DigitalHubTask.API.Infrastructure;
using DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalHubTask.API.Controllers
{
    [ApiExplorerSettings(GroupName = "DigitalHubTask")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditLogsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuditLogsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAuditLogs")]
        public async Task<ActionResult<GetAuditLogsQueryResponse>> GetAuditLogs([FromQuery] GetAuditLogsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }
    }
}
