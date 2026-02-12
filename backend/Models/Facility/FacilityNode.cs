using System.Text.Json.Serialization;

namespace Jbfarmhubbend.Models.Facility
{
    public class FacilityNode : BaseEntity
    {
        public int? ParentId { get; set; }
        public FacilityNode? Parent { get; set; }
        public ICollection<FacilityNode> Children { get; set; } = new List<FacilityNode>();

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // Enum or String constraint commonly used: "Farm", "Zone", "Building", "Room", "Pen"
        public string Type { get; set; } = string.Empty; 
    }
}
