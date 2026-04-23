using DigitalHubTask.Application.Abstractions.Messaging;

namespace DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs
{
    public class GetAuditLogsQuery : IQuery<GetAuditLogsQueryResponse>
    {
        public string? SearchTerm { get; set; }
        public string? Cursor { get; set; }
        public int? pageSize { get; set; } = 10;
    }
}
