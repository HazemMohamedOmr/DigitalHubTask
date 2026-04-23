using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Domian.Models.AuditLogs
{
    public class AuditLog : BaseEntity<Guid>
    {
        public string UserId { get; set; }
        public string Action { get; set; }
        public string ActionName { get; set; }
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string MetaData { get; set; }
    }
}
