namespace FoodInventoryAPI.Models.Dto;

public class FoodItemDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool RequiresColdStorage { get; set; }
}