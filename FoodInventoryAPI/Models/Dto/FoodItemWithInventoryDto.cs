namespace FoodInventoryAPI.Models.Dto;

public class FoodItemWithInventoryDto
{
    public int ItemID { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool RequiresColdStorage { get; set; }
        
    // Computed inventory properties
    public int TotalQuantity { get; set; }
    public int BatchCount { get; set; }
    public decimal TotalValue { get; set; }
    public DateTime? NextExpirationDate { get; set; }
        
    // List of inventory batches (without back-reference to FoodItem)
    public List<InventoryDto> InventoryBatches { get; set; } = new();
}