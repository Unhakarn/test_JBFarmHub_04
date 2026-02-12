using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.Warehouse
{
    public class ReceiveStockRequest
    {
        [Required]
        public string TransactionType { get; set; } = "Receive"; // Receive
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string SourceDocumentType { get; set; } = string.Empty; // e.g., "PurchaseRequest"
        public int? SourceDocumentId { get; set; }

        public string Remarks { get; set; } = string.Empty;

        [Required]
        public List<ReceiveStockLineRequest> Lines { get; set; } = new List<ReceiveStockLineRequest>();
    }

    public class ReceiveStockLineRequest
    {
        [Required]
        public int ItemId { get; set; }

        public string LotNumber { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
        public string SupplierLotNumber { get; set; } = string.Empty;

        [Required]
        public int ToWarehouseId { get; set; }

        [Required]
        [Range(0.0001, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        public int UomId { get; set; }

        public decimal UnitCost { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
