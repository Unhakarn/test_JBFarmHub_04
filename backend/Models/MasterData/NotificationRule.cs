namespace Jbfarmhubbend.Models.MasterData
{
    public class NotificationRule : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ConditionJson { get; set; } = string.Empty; // Store logic as JSON or use specific fields
        public string MessageTemplate { get; set; } = string.Empty;
        public string? TargetRole { get; set; }
    }
}
