namespace Jbfarmhubbend.Models.MasterData
{
    public class ItemUOM : BaseEntity
    {
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int UomId { get; set; }
        public UOM Uom { get; set; } = null!;

        public decimal ConversionFactor { get; set; } = 1; // How many BaseUOMs are in this UOM
        public string? Barcode { get; set; }
    }
}
