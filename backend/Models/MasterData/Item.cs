namespace Jbfarmhubbend.Models.MasterData
{
    public class Item : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        
        public int ItemCategoryId { get; set; }
        public ItemCategory ItemCategory { get; set; } = null!;

        public int BaseUomId { get; set; }
        public UOM BaseUom { get; set; } = null!;

        public int? ItemLotPolicyId { get; set; }
        public ItemLotPolicy? ItemLotPolicy { get; set; }

        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        
        public ICollection<ItemUOM> ItemUOMs { get; set; } = new List<ItemUOM>();
    }
}
