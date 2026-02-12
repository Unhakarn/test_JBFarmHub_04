namespace Jbfarmhubbend.DTOs.Responses.Warehouse
{
    public class StockBalanceResponse
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;

        public int ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;

        public int? StockLotId { get; set; }
        public string LotNumber { get; set; } = string.Empty;

        public decimal Quantity { get; set; }
        public string UomName { get; set; } = string.Empty;
    }
}
