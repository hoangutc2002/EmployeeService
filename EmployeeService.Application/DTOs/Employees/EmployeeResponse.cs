using EmployeeService.Application.DTOs.Departments;
using EmployeeService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Application.DTOs.Employees
{
    public class EmployeeResponse
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public DepartmentResponse? Department { get; set; }

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }

        public EmployeeStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
    }
}
