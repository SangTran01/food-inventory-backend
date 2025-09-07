namespace FoodInventoryAPI.Models.Dto;

public class InventoryDto
{
    public int InventoryID { get; set; }
    public int Quantity { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime DateReceived { get; set; }
    public int DaysUntilExpiration => (ExpirationDate.Date - DateTime.Now.Date).Days;
    public string ExpirationStatus => DaysUntilExpiration <= 3 ? "Urgent" : 
        DaysUntilExpiration <= 7 ? "Soon" : "OK";
}