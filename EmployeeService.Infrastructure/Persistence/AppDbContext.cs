using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Infrastructure.Persistence
{
    public partial class AppDbContext : IdentityDbContext<AppUser>
    {
        private AuditSaveChangesInterceptor? _audit;
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        public AppDbContext(
                    DbContextOptions<AppDbContext> options,
                    AuditSaveChangesInterceptor audit
        ) : base(options)
        {
            _audit = audit;
        }
        public override int SaveChanges()
        {
            WriteAuditLogs();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await WriteAuditLogsAsync(cancellationToken);
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void WriteAuditLogs()
        {
            var logs = _audit.CreateAuditLogs(ChangeTracker);
            if (logs.Count > 0) AuditLogs.AddRange(logs);
        }

        private async Task WriteAuditLogsAsync(CancellationToken ct)
        {
            var logs = _audit.CreateAuditLogs(ChangeTracker);
            if (logs.Count > 0) await AuditLogs.AddRangeAsync(logs, ct);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>(b =>
            {
                b.ToTable("departments");
                b.HasKey(x => x.Id);

                b.Property(x => x.Code).HasColumnName("code").HasMaxLength(50).IsRequired();
                b.Property(x => x.Name).HasColumnName("name").HasMaxLength(255).IsRequired();

                b.Property(x => x.CreatedAt).HasColumnName("created_at");
                b.Property(x => x.UpdatedAt).HasColumnName("updated_at");
                b.Property(x => x.IsDeleted).HasColumnName("is_deleted");

                b.HasIndex(x => x.Code).IsUnique().HasFilter("is_deleted = false");

                b.HasQueryFilter(x => !x.IsDeleted);
            });

            modelBuilder.Entity<Employee>(b =>
            {
                b.ToTable("employees");
                b.HasKey(x => x.Id);

                b.Property(x => x.EmployeeCode).HasColumnName("employee_code").HasMaxLength(50).IsRequired();
                b.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(255).IsRequired();

                b.Property(x => x.DepartmentId).HasColumnName("department_id");

                b.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(50);
                b.Property(x => x.Address).HasColumnName("address").HasMaxLength(500);
                b.Property(x => x.Email).HasColumnName("email").HasMaxLength(255);

                b.Property(x => x.Status).HasColumnName("status");
                b.Property(x => x.IsDeleted).HasColumnName("is_deleted");

                b.Property(x => x.CreatedAt).HasColumnName("created_at");
                b.Property(x => x.UpdatedAt).HasColumnName("updated_at");

                b.HasIndex(x => x.EmployeeCode).IsUnique().HasFilter("is_deleted = false"); ;
                b.HasIndex(x => x.Email).IsUnique().HasFilter("is_deleted = false");

                b.HasOne(x => x.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(x => x.DepartmentId);

                b.HasQueryFilter(x => !x.IsDeleted);
            });

            modelBuilder.Entity<AuditLog>(b =>
            {
                b.ToTable("audit_logs");
                b.HasKey(x => x.Id);

                b.Property(x => x.TableName).HasColumnName("table_name").HasMaxLength(200).IsRequired();
                b.Property(x => x.Action).HasColumnName("action").HasMaxLength(20).IsRequired();

                b.Property(x => x.KeyValues).HasColumnName("key_values");
                b.Property(x => x.OldValues).HasColumnName("old_values");
                b.Property(x => x.NewValues).HasColumnName("new_values");
                b.Property(x => x.ChangedColumns).HasColumnName("changed_columns");

                b.Property(x => x.UserId).HasColumnName("user_id");
                b.Property(x => x.UserName).HasColumnName("user_name");

                b.Property(x => x.CreatedAt).HasColumnName("created_at");
            });
        }
    }
}
