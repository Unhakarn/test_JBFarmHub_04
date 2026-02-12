using System;
using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.Models.Common
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string UserDisplayName { get; set; } = string.Empty; // Full name for readability
        public string Type { get; set; } = string.Empty; // Create, Update, Delete
        public string TableName { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? AffectedColumns { get; set; }
        public string PrimaryKey { get; set; } = string.Empty;
    }
}
