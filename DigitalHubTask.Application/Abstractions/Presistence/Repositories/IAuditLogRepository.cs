using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs;
using DigitalHubTask.Domian.Models.AuditLogs;

namespace DigitalHubTask.Application.Abstractions.Presistence.Repositories
{
    public interface IAuditLogRepository : IRepository<AuditLog, Guid>
    {
        Task<CursorPaginatedResponse<AuditLogResponse>> GetCursorPaginatedAsync(
            string? cursor,
            string? searchTerm,
            int? pageSize,
            CancellationToken cancellationToken = default);
    }
}
