namespace FoodInventoryAPI.Models.Dto;

public class UpdateFoodItemDto
{
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool RequiresColdStorage { get; set; }
}