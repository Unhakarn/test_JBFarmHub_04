using Jbfarmhubbend.Models.MasterData;

namespace Jbfarmhubbend.Models.Purchase
{
    public class PurchaseRequestLine : BaseEntity
    {
        public int PurchaseRequestId { get; set; }
        public PurchaseRequest PurchaseRequest { get; set; } = null!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public decimal Quantity { get; set; }
        public int UomId { get; set; }
        public UOM UOM { get; set; } = null!;

        public decimal EstimatedPrice { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
