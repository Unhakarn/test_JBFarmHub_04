using System.Text.Json.Serialization;

namespace Jbfarmhubbend.Models.MasterData
{
    public class ItemLotPolicy : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public bool IsLotRequired { get; set; }
        public bool IsExpiryRequired { get; set; }
        
        // Strategy: "FIFO", "FEFO", "Manual"
        public string Strategy { get; set; } = "FIFO";
    }
}
