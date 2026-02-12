using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.Purchase
{
    public class CreatePurchaseRequest
    {
        [Required]
        public int FacilityId { get; set; }

        public string Urgency { get; set; } = "Normal"; // Normal, High, Urgent
        public string Remarks { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<PurchaseRequestLineRequest> Lines { get; set; } = new List<PurchaseRequestLineRequest>();
    }

    public class PurchaseRequestLineRequest
    {
        [Required]
        public int ItemId { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        public int UomId { get; set; }

        public decimal EstimatedPrice { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
