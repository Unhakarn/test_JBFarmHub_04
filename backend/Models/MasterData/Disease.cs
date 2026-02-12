namespace Jbfarmhubbend.Models.MasterData
{
    public class Disease : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? SymptomDescription { get; set; }
    }
}
