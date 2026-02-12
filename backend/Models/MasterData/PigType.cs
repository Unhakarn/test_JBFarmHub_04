namespace Jbfarmhubbend.Models.MasterData
{
    public class PigType : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty; // Nursery, Fattening, Breeder
        public string? Description { get; set; }
    }
}
