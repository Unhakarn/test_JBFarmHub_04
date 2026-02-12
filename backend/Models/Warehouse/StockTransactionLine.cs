using Jbfarmhubbend.Models.MasterData;

namespace Jbfarmhubbend.Models.Warehouse
{
    public class StockTransactionLine : BaseEntity
    {
        public int StockTransactionId { get; set; }
        public StockTransaction StockTransaction { get; set; } = null!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int? StockLotId { get; set; }
        public StockLot? StockLot { get; set; }

        public int FromWarehouseId { get; set; }
        public Warehouse FromWarehouse { get; set; } = null!;

        public int ToWarehouseId { get; set; }
        public Warehouse ToWarehouse { get; set; } = null!;

        public decimal Quantity { get; set; }
        public int UomId { get; set; }
        public UOM UOM { get; set; } = null!;

        public decimal UnitCost { get; set; }
    }
}
