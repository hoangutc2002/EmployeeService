using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EmployeeService.Infrastructure.Persistence
{
    public class AuditSaveChangesInterceptor
    {
        private readonly ICurrentUserService _currentUser;

        public AuditSaveChangesInterceptor(ICurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }

        public List<AuditLog> CreateAuditLogs(ChangeTracker changeTracker)
        {
            var result = new List<AuditLog>();

            changeTracker.DetectChanges();

            foreach (var entry in changeTracker.Entries())
            {
                if (entry.Entity is AuditLog) continue;

                if (entry.State != EntityState.Added &&
                    entry.State != EntityState.Modified &&
                    entry.State != EntityState.Deleted)
                    continue;

                var tableName = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name;
                var action = entry.State == EntityState.Added ? "INSERT"
                           : entry.State == EntityState.Modified ? "UPDATE"
                           : "DELETE";

                var keyValues = new Dictionary<string, object?>();
                foreach (var prop in entry.Properties.Where(p => p.Metadata.IsPrimaryKey()))
                {
                    keyValues[prop.Metadata.Name] = prop.CurrentValue;
                }

                var oldValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();
                var changedColumns = new List<string>();

                if (entry.State == EntityState.Added)
                {
                    foreach (var p in entry.Properties)
                    {
                        newValues[p.Metadata.Name] = p.CurrentValue;
                    }
                }
                else if (entry.State == EntityState.Deleted)
                {
                    foreach (var p in entry.Properties)
                    {
                        oldValues[p.Metadata.Name] = p.OriginalValue;
                    }
                }
                else if (entry.State == EntityState.Modified)
                {
                    foreach (var p in entry.Properties)
                    {
                        if (!p.IsModified) continue;

                        changedColumns.Add(p.Metadata.Name);
                        oldValues[p.Metadata.Name] = p.OriginalValue;
                        newValues[p.Metadata.Name] = p.CurrentValue;
                    }
                }

                var log = new AuditLog
                {
                    TableName = tableName,
                    Action = action,
                    KeyValues = JsonSerializer.Serialize(keyValues),
                    OldValues = oldValues.Count == 0 ? null : JsonSerializer.Serialize(oldValues),
                    NewValues = newValues.Count == 0 ? null : JsonSerializer.Serialize(newValues),
                    ChangedColumns = changedColumns.Count == 0 ? null : JsonSerializer.Serialize(changedColumns),
                    UserId = _currentUser.UserId,
                    UserName = _currentUser.UserName
                };

                result.Add(log);
            }

            return result;
        }
    }
}
