namespace Jbfarmhubbend.Models.MasterData
{
    public class MortalityCause : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        
        public int MortalityTypeId { get; set; }
        public MortalityType MortalityType { get; set; } = null!;
    }
}
