using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Domain.Entities.BaseEntities;

namespace TransportAccounting.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
        public string UserId { get; set; } = null!; // FK AspNetUsers
        public string Action { get; set; } = null!;
        public string? TableName { get; set; }
        public Guid? RecordId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
