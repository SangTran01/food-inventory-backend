namespace FoodInventoryAPI.Models.Dto;

public class InventorySummaryDto
{
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public decimal TotalValue { get; set; }
    public int BatchCount { get; set; }
    public DateTime? OldestExpirationDate { get; set; }
    public bool HasExpiringItems { get; set; }
}