using DigitalHubTask.API.Extensions;
using DigitalHubTask.API.Infrastructure;
using DigitalHubTask.Application.UseCases.Courses.CreateCourse;
using DigitalHubTask.Application.UseCases.Courses.EnrollCourse;
using DigitalHubTask.Application.UseCases.Courses.GetCourses;
using DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments;
using DigitalHubTask.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalHubTask.API.Controllers
{
    [ApiExplorerSettings(GroupName = "DigitalHubTask")]
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CoursesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateCourse")]
        public async Task<ActionResult<CreateCourseCommandResponse>> CreateCourse([FromBody] CreateCourseCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }

        [HttpGet("GetCourses")]
        public async Task<ActionResult<GetCoursesQueryResponse>> GetCourses([FromQuery] GetCoursesQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }

        [HttpGet("MyEnrollments")]
        [Authorize(Roles = RoleConstants.Student)]
        public async Task<ActionResult<GetMyEnrollmentsQueryResponse>> GetMyEnrollments([FromQuery] GetMyEnrollmentsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }

        [HttpPost("EntrollCourse")]
        [Authorize(Roles = RoleConstants.Student)]
        public async Task<ActionResult<EnrollCourseCommandResponse>> Enroll([FromBody] EnrollCourseCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.Match(data => Ok(data), CustomResults.Problem);
        }
    }
}
