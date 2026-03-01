using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Domain.Entities
{
    public class AuditLog
    {
        public long Id { get; set; }

        public string TableName { get; set; } = default!;
        public string Action { get; set; } = default!; // INSERT, UPDATE, DELETE

        public string? KeyValues { get; set; }         // JSON
        public string? OldValues { get; set; }         // JSON
        public string? NewValues { get; set; }         // JSON
        public string? ChangedColumns { get; set; }    // JSON array

        public string? UserId { get; set; }
        public string? UserName { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
