using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.DTOs;
using DigitalHubTask.Domian.Models.AuditLogs;

namespace DigitalHubTask.Infrastructure.BackgroundJobs
{
    public class AuditLogJobService(IUnitOfWork unitOfWork) : IAuditLogJobService
    {
        public async Task ProcessAsync(AuditLogEntry entry)
        {
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = entry.UserId,
                Action = entry.Action,
                ActionName = entry.ActionName,
                EntityName = entry.EntityName,
                EntityId = entry.EntityId,
                MetaData = entry.MetaData,
            };

            await unitOfWork.AuditLogs.AddAsync(auditLog);
            await unitOfWork.SaveAsync();
        }
    }
}
