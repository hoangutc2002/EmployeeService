using EmployeeService.Domain.Entities;
using EmployeeService.Domain.Enums;
using EmployeeService.Infrastructure.Identity;
using EmployeeService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Infrastructure.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db, UserManager<AppUser> userManager, CancellationToken ct)
        {
            await db.Database.MigrateAsync(ct);

            if (!await db.Departments.AnyAsync(ct))
            {
                var d1 = new Department { Code = "HCNS", Name = "Hành chính nhân sự" };
                var d2 = new Department { Code = "KETOAN", Name = "Kế toán" };
                var d3 = new Department { Code = "KITHUAT", Name = "Kỹ thuật" };
                db.Departments.AddRange(d1, d2, d3);
                await db.SaveChangesAsync(ct);

                db.Employees.AddRange(
                    new Employee { EmployeeCode = "NV001", FullName = "Nguyễn Văn A", DepartmentId = d1.Id, Email = "a@example.com", Phone = "0900000001", Address = "Hà Nội", Status = EmployeeStatus.Active },
                    new Employee { EmployeeCode = "NV002", FullName = "Trần Thị B", DepartmentId = d2.Id, Email = "b@example.com", Phone = "0900000002", Address = "Hà Nội", Status = EmployeeStatus.Active }
                );
                await db.SaveChangesAsync(ct);
            }

            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null)
            {
                var u = new AppUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(u, "123456");
            }
        }
    }
}
