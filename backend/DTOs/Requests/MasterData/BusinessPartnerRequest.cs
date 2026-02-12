using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.MasterData
{
    public class BusinessPartnerRequest
    {
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = "Vendor"; // "Vendor", "Customer", "Both"

        public string? TaxId { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
