using Jbfarmhubbend.Models.Auth;

namespace Jbfarmhubbend.Models.Warehouse
{
    public class StockTransaction : BaseEntity
    {
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string TransactionType { get; set; } = string.Empty; // Receive, Issue, Transfer, Adjust
        
        // Link to source document if any (e.g., PR ID or PO ID)
        public string SourceDocumentType { get; set; } = string.Empty;
        public int? SourceDocumentId { get; set; }

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public string Remarks { get; set; } = string.Empty;

        public ICollection<StockTransactionLine> Lines { get; set; } = new List<StockTransactionLine>();
    }
}
