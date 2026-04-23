using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Application.Common.Bases;
using DigitalHubTask.Application.UseCases.AuditLogs.GetAuditLogs;
using DigitalHubTask.Domian.Models.AuditLogs;
using DigitalHubTask.Presistence.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace DigitalHubTask.Presistence.Repository.Repositories
{
    public class AuditLogRepository : BaseRepository<AuditLog, Guid>, IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<CursorPaginatedResponse<AuditLogResponse>> GetCursorPaginatedAsync(
            string? cursor,
            string? searchTerm,
            int? pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(a => a.Action.Contains(searchTerm)
                    || a.ActionName.Contains(searchTerm)
                    || a.EntityName.Contains(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);

            if (!string.IsNullOrEmpty(cursor))
            {
                var ticks = long.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(cursor)));
                var cursorDate = new DateTime(ticks, DateTimeKind.Utc);
                query = query.Where(x => x.CreatedAt < cursorDate);
            }

            var size = pageSize ?? 10;

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Take(size + 1)
                .Select(a => new AuditLogResponse
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    Action = a.Action,
                    ActionName = a.ActionName,
                    EntityName = a.EntityName,
                    EntityId = a.EntityId,
                    MetaData = a.MetaData,
                    CreatedAt = a.CreatedAt,
                })
                .ToListAsync(cancellationToken);

            var hasMore = items.Count > size;
            if (hasMore)
                items.RemoveAt(items.Count - 1);

            string? nextCursor = null;
            if (hasMore && items.Count > 0)
            {
                var lastTicks = items[^1].CreatedAt.Ticks;
                nextCursor = Convert.ToBase64String(Encoding.UTF8.GetBytes(lastTicks.ToString()));
            }

            return new CursorPaginatedResponse<AuditLogResponse>
            {
                Items = items,
                NextCursor = nextCursor,
                HasMore = hasMore,
                TotalCount = totalCount,
            };
        }
    }
}
