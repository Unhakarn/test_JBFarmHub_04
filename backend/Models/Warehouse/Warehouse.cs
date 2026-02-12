using Jbfarmhubbend.Models.Facility;

namespace Jbfarmhubbend.Models.Warehouse
{
    public class Warehouse : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // A warehouse is usually located at a specific Farm or Building
        public int FacilityNodeId { get; set; }
        public FacilityNode FacilityNode { get; set; } = null!;

        public bool IsSystemWarehouse { get; set; } // e.g., "Transit" or "Virtual"
    }
}
