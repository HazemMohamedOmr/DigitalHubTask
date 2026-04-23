namespace DigitalHubTask.Application.DTOs
{
    public sealed record AuditLogEntry(
        string UserId,
        string Action,
        string ActionName,
        string EntityName,
        string EntityId,
        string MetaData,
        DateTime OccurredAt
    );
}
