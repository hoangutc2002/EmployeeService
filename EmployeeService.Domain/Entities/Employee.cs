using EmployeeService.Domain.Enums;
using EmployeeService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string EmployeeCode { get; set; } = default!;
        public string FullName { get; set; } = default!;

        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }

        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        public bool IsDeleted { get; set; } = false;

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
