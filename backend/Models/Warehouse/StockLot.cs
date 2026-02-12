using Jbfarmhubbend.Models.MasterData;

namespace Jbfarmhubbend.Models.Warehouse
{
    public class StockLot : BaseEntity
    {
        public string LotNumber { get; set; } = string.Empty;
        
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public DateTime? ExpiryDate { get; set; }
        public DateTime ProductionDate { get; set; } = DateTime.UtcNow;

        public string SupplierLotNumber { get; set; } = string.Empty;
        
        public string Remarks { get; set; } = string.Empty;
    }
}
