using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.Enrollments.GetMyEnrollments
{
    public class GetMyEnrollmentsQuery : IQuery<GetMyEnrollmentsQueryResponse>
    {
        public string? SearchTerm { get; set; }
        public int? pageNumber { get; set; } = 1;
        public int? pageSize { get; set; } = 10;
    }
}
