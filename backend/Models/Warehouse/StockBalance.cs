using Jbfarmhubbend.Models.MasterData;

namespace Jbfarmhubbend.Models.Warehouse
{
    public class StockBalance : BaseEntity
    {
        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int? StockLotId { get; set; }
        public StockLot? StockLot { get; set; }

        public decimal Quantity { get; set; }
        public int UomId { get; set; }
        public UOM UOM { get; set; } = null!;

        [System.ComponentModel.DataAnnotations.Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}
