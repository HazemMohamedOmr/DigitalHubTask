using DigitalHubTask.Application.Common.Bases;

namespace DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs
{
    public class GetAuditLogsQueryResponse : CursorPaginatedResponse<AuditLogResponse>
    {
    }

    public class AuditLogResponse
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string? MetaData { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
