using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Domian.Models.Courses;
using DigitalHubTask.Domian.Models.Enrollments;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.Courses.EnrollCourse
{
    public class EnrollCourseCommandHandler : ICommandHandler<EnrollCourseCommand, EnrollCourseCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public EnrollCourseCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<EnrollCourseCommandResponse>> Handle(EnrollCourseCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var studentId = _currentUserService.UserId;

                var student = await _unitOfWork.Students.FindByIdAsync(studentId!, cancellationToken);
                if (student is null)
                    return Result.Failure<EnrollCourseCommandResponse>(Error.NotFound("Student not found."));

                var course = await _unitOfWork.Courses.FindByIdAsync(command.CourseId, cancellationToken);
                if (course is null)
                    return Result.Failure<EnrollCourseCommandResponse>(Error.NotFound("Course not found."));

                var alreadyEnrolled = await _unitOfWork.Enrollments.AnyAsync(
                    e => e.StudentId == studentId && e.CourseId == command.CourseId, cancellationToken);
                if (alreadyEnrolled)
                    return Result.Failure<EnrollCourseCommandResponse>(Error.Conflict("Student is already enrolled in this course."));

                var enrollment = new Enrollment
                {
                    StudentId = studentId!,
                    CourseId = command.CourseId,
                };

                await _unitOfWork.Enrollments.AddAsync(enrollment, cancellationToken);

                enrollment.RaiseDomainEvent(new CourseEnrolledDomainEvent(
                    StudentId: studentId!,
                    StudentName: student.Name,
                    CourseId: course.Id,
                    CourseName: course.Name,
                    CourseCode: course.Code,
                    EnrollmentId: enrollment.Id,
                    OccurredAt: DateTime.UtcNow
                ));

                await _unitOfWork.SaveAsync(cancellationToken);

                return new EnrollCourseCommandResponse
                {
                    EnrollmentId = enrollment.Id,
                    CourseId = course.Id,
                    CourseName = course.Name,
                    CourseCode = course.Code,
                    EnrolledAt = enrollment.CreatedAt,
                };
            }
            catch (Exception ex)
            {
                return Result.Failure<EnrollCourseCommandResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
