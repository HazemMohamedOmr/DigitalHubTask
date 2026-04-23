using DigitalHubTask.Application.DTOs;

namespace DigitalHubTask.Application.Abstractions.Infrastructure
{
    public interface IAuditLogJobService
    {
        Task ProcessAsync(AuditLogEntry entry);
    }
}
