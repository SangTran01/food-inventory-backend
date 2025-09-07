namespace FoodInventoryAPI.Models.Dto;

public class InventoryWithItemDto
{
    public int InventoryID { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime DateReceived { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal BatchValue => Quantity * UnitPrice;
    public int DaysUntilExpiration => (ExpirationDate.Date - DateTime.Now.Date).Days;
}