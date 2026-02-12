namespace Jbfarmhubbend.DTOs.Responses.Facility
{
    public class FacilityNodeResponse
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        
        // Count of children or list of children if needed for tree view
        public int ChildrenCount { get; set; }
    }

    public class FacilityTreeResponse : FacilityNodeResponse
    {
        public List<FacilityTreeResponse> Children { get; set; } = new List<FacilityTreeResponse>();
    }
}
