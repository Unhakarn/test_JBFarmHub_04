namespace Jbfarmhubbend.Models.MasterData
{
    public class TreatmentType : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty; // Injection, Oral, Spray
    }
}
