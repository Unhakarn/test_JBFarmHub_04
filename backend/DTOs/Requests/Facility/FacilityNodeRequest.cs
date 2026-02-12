using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.Facility
{
    public class FacilityNodeRequest
    {
        public int? ParentId { get; set; }

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string Type { get; set; } = string.Empty; // "Farm", "Zone", "Building", "Room", "Pen"
    }
}
