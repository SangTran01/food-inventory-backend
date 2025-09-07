using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodInventoryAPI.Models;

public class Inventory
{
    [Key]
    public int InventoryID { get; set; }
        
    public int ItemID { get; set; }
        
    public int Quantity { get; set; }
        
    [DataType(DataType.Date)]
    public DateTime ExpirationDate { get; set; }
        
    [DataType(DataType.Date)]
    public DateTime DateReceived { get; set; }
        
    // Navigation property - each inventory record belongs to one food item
    [ForeignKey("ItemID")]
    public virtual FoodItem FoodItem { get; set; } = null!;
}