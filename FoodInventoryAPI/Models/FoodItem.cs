using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodInventoryAPI.Models;

public class FoodItem
{
    [Key]
    public int ItemID { get; set; }
        
    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;
        
    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;
        
    [Column(TypeName = "decimal(8,2)")]
    public decimal UnitPrice { get; set; }
        
    public bool RequiresColdStorage { get; set; }
        
    // Navigation property - one food item can have many inventory records
    public virtual ICollection<Inventory> InventoryRecords { get; set; } = new List<Inventory>();
}