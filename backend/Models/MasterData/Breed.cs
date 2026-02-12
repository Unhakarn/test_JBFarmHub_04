namespace Jbfarmhubbend.Models.MasterData
{
    public class Breed : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
