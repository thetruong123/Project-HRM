using Microsoft.EntityFrameworkCore.ChangeTracking;
using SEP490_G161_Fall2025_HRMS.Models;
using System.Text.Json;

namespace SEP490_G161_Fall2025_HRMS.Helpers.Models
{
    public class AuditEntry
    {
        public AuditEntry(EntityEntry entry)
        {
            Entry = entry;
        }
        public EntityEntry Entry { get; }
        public string UserId { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string TableName { get; set; }
        public Dictionary<string, object> KeyValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> OldValues { get; } = new Dictionary<string, object>();
        public Dictionary<string, object> NewValues { get; } = new Dictionary<string, object>();
        public string Action { get; set; }
        public List<string> ChangedColumns { get; } = new List<string>();
        public List<PropertyEntry> TemporaryProperties { get; } = new List<PropertyEntry>();

        public bool HasTemporaryProperties => TemporaryProperties.Any();

        public AuditLog ToAudit()
        {
            var audit = new AuditLog();
            audit.UserId = int.TryParse(UserId, out int uid) ? uid : null; // Parse String UserId sang Int
            audit.IpAddress = IpAddress;
            audit.UserAgent = UserAgent;
            audit.TableName = TableName;
            audit.Action = Action;
            audit.Timestamp = DateTime.UtcNow.AddHours(7);
            if (KeyValues.Count == 1)
            {
                audit.EntityId = KeyValues.First().Value?.ToString() ?? "";
            }
            else
            {
                audit.EntityId = JsonSerializer.Serialize(KeyValues);
            }
            audit.OldValues = OldValues.Count == 0 ? null : JsonSerializer.Serialize(OldValues);
            audit.NewValues = NewValues.Count == 0 ? null : JsonSerializer.Serialize(NewValues);
            audit.AffectedColumns = ChangedColumns.Count == 0 ? null : string.Join(",", ChangedColumns);

            return audit;
        }
    }
}
