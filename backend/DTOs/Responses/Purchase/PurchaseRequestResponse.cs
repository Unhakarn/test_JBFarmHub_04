namespace Jbfarmhubbend.DTOs.Responses.Purchase
{
    public class PurchaseRequestResponse
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Urgency { get; set; } = string.Empty;
        
        public int RequestorId { get; set; }
        public string RequestorName { get; set; } = string.Empty;

        public int FacilityId { get; set; }
        public string FacilityName { get; set; } = string.Empty;

        public string Remarks { get; set; } = string.Empty;

        public List<PurchaseRequestLineResponse> Lines { get; set; } = new List<PurchaseRequestLineResponse>();
    }

    public class PurchaseRequestLineResponse
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;

        public decimal Quantity { get; set; }
        public int UomId { get; set; }
        public string UomName { get; set; } = string.Empty;

        public decimal EstimatedPrice { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
