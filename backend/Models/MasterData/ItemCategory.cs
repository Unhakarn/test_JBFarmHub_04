namespace Jbfarmhubbend.Models.MasterData
{
    public class ItemCategory : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public ItemCategory? Parent { get; set; }
    }
}
