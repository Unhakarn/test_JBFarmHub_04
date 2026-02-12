using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.MasterData
{
    public class ItemDTO
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        public int ItemCategoryId { get; set; }
        public string? ItemCategoryName { get; set; } // Extra field for convenience

        public int BaseUomId { get; set; }
        public string? BaseUomName { get; set; } // Extra field for convenience

        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
    
    public class ItemCreateDTO
    {
        [Required] public string Code { get; set; } = string.Empty;
        [Required] public string Name { get; set; } = string.Empty;
        public int ItemCategoryId { get; set; }
        public int BaseUomId { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
    }
}
