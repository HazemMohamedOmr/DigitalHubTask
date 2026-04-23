using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Domian.Models.Courses;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.Courses.CreateCourse
{
    public class CreateCourseCommandHandler : ICommandHandler<CreateCourseCommand, CreateCourseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCourseCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CreateCourseCommandResponse>> Handle(CreateCourseCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var codeExists = await _unitOfWork.Courses.AnyAsync(c => c.Code == command.Code, cancellationToken);
                if (codeExists)
                    return Result.Failure<CreateCourseCommandResponse>(Error.Conflict("A course with this code already exists."));

                var course = new Course
                {
                    Name = command.Name,
                    Code = command.Code,
                    Description = command.Description,
                };

                await _unitOfWork.Courses.AddAsync(course, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                return new CreateCourseCommandResponse
                {
                    Id = course.Id,
                    Code = course.Code,
                    Name = course.Name,
                    Description = course.Description,
                    CreatedAt = course.CreatedAt,
                };
            }
            catch (Exception ex)
            {
                return Result.Failure<CreateCourseCommandResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
