namespace Jbfarmhubbend.Models.MasterData
{
    public class Notification : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        
        public int UserId { get; set; } // Recipient
        // We can link to User class or just store Id to decouple if needed. Linking is safer.
        
        public bool IsRead { get; set; }

        public int? RelatedEntityId { get; set; }
        public string? RelatedEntityType { get; set; }
    }
}
