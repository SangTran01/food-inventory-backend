using FoodInventoryAPI.Data;
using FoodInventoryAPI.Models;
using FoodInventoryAPI.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodInventoryAPI.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class FoodItemsController : ControllerBase
    {
        private readonly FoodInventoryContext _context;
        
        public FoodItemsController(FoodInventoryContext context)
        {
            _context = context;
        }
        
        // GET: api/fooditems - Simple list
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodItemDto>>> GetFoodItems()
        {
            var foodItems = await _context.FoodItems
                .Select(f => new FoodItemDto
                {
                    ItemId = f.ItemID,
                    ItemName = f.ItemName,
                    Category = f.Category,
                    UnitPrice = f.UnitPrice,
                    RequiresColdStorage = f.RequiresColdStorage
                })
                .ToListAsync();
                
            return Ok(foodItems);
        }
        
        // GET: api/fooditem/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FoodItemWithInventoryDto>> GetFoodItem(int id)
        {
            var foodItem = await _context.FoodItems
                .Where(f => f.ItemID == id)
                .Select(f => new FoodItemWithInventoryDto
                {
                    ItemID = f.ItemID,
                    ItemName = f.ItemName,
                    Category = f.Category,
                    UnitPrice = f.UnitPrice,
                    RequiresColdStorage = f.RequiresColdStorage,
                    TotalQuantity = f.InventoryRecords.Sum(i => i.Quantity),
                    BatchCount = f.InventoryRecords.Count(),
                    TotalValue = f.InventoryRecords.Sum(i => i.Quantity) * f.UnitPrice,
                    NextExpirationDate = f.InventoryRecords.Any() ? f.InventoryRecords.Min(i => i.ExpirationDate) : null,
                    InventoryBatches = f.InventoryRecords.Select(i => new InventoryDto
                    {
                        InventoryID = i.InventoryID,
                        Quantity = i.Quantity,
                        ExpirationDate = i.ExpirationDate,
                        DateReceived = i.DateReceived
                    }).ToList()
                })
                .FirstOrDefaultAsync();
                
            if (foodItem == null)
            {
                return NotFound();
            }
            
            return Ok(foodItem);
        }
        
        // GET: api/fooditems/inventory-summary
        [HttpGet("inventory-summary")]
        public async Task<ActionResult<IEnumerable<InventorySummaryDto>>> GetInventorySummary()
        {
            var summary = await _context.FoodItems
                .Select(f => new InventorySummaryDto
                {
                    ItemName = f.ItemName,
                    Category = f.Category,
                    TotalQuantity = f.InventoryRecords.Sum(i => i.Quantity),
                    TotalValue = f.InventoryRecords.Sum(i => i.Quantity) * f.UnitPrice,
                    BatchCount = f.InventoryRecords.Count(),
                    OldestExpirationDate = f.InventoryRecords.Any() ? f.InventoryRecords.Min(i => i.ExpirationDate) : null,
                    HasExpiringItems = f.InventoryRecords.Any(i => i.ExpirationDate <= DateTime.Now.AddDays(7))
                })
                .OrderByDescending(s => s.TotalValue)
                .ToListAsync();
                
            return Ok(summary);
        }
        
        // GET: api/fooditems/expiring-soon
        [HttpGet("expiring-soon")]
        public async Task<ActionResult<IEnumerable<InventoryWithItemDto>>> GetExpiringItems()
        {
            var expiringItems = await _context.Inventory
                .Include(i => i.FoodItem)
                .Where(i => i.ExpirationDate <= DateTime.Now.AddDays(14))
                .Select(i => new InventoryWithItemDto
                {
                    InventoryID = i.InventoryID,
                    ItemName = i.FoodItem.ItemName,
                    Category = i.FoodItem.Category,
                    Quantity = i.Quantity,
                    ExpirationDate = i.ExpirationDate,
                    DateReceived = i.DateReceived,
                    UnitPrice = i.FoodItem.UnitPrice
                })
                .OrderBy(i => i.ExpirationDate)
                .ToListAsync();
                
            return Ok(expiringItems);
        }
        
        // GET: api/fooditems/categories - Bonus endpoint
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<object>>> GetCategorySummary()
        {
            var categories = await _context.FoodItems
                .GroupBy(f => f.Category)
                .Select(g => new {
                    Category = g.Key,
                    ItemCount = g.Count(),
                    TotalInventoryValue = g.Sum(f => f.InventoryRecords.Sum(i => i.Quantity) * f.UnitPrice),
                    RequiresColdStorage = g.Any(f => f.RequiresColdStorage)
                })
                .OrderBy(c => c.Category)
                .ToListAsync();
                
            return Ok(categories);
        }
        
        [HttpPost]
        public async Task<ActionResult<FoodItemDto>> CreateFoodItem(CreateFoodItemDto createDto)
        {
            var foodItem = new FoodItem
            {
                ItemName = createDto.ItemName,
                Category = createDto.Category,
                UnitPrice = createDto.UnitPrice,
                RequiresColdStorage = createDto.RequiresColdStorage
            };
            
            _context.FoodItems.Add(foodItem);
            await _context.SaveChangesAsync();
            
            var responseDto = new FoodItemDto
            {
                ItemId = foodItem.ItemID,
                ItemName = foodItem.ItemName,
                Category = foodItem.Category,
                UnitPrice = foodItem.UnitPrice,
                RequiresColdStorage = foodItem.RequiresColdStorage
            };
            
            return CreatedAtAction(nameof(GetFoodItem), new { id = foodItem.ItemID }, responseDto);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFoodItem(int id, UpdateFoodItemDto updateDto)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null)
            {
                return NotFound();
            }
            
            foodItem.ItemName = updateDto.ItemName;
            foodItem.Category = updateDto.Category;
            foodItem.UnitPrice = updateDto.UnitPrice;
            foodItem.RequiresColdStorage = updateDto.RequiresColdStorage;
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await FoodItemExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            
            return NoContent();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFoodItem(int id)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null)
            {
                return NotFound();
            }
            
            // Check if there's existing inventory
            var hasInventory = await _context.Inventory.AnyAsync(i => i.ItemID == id);
            if (hasInventory)
            {
                return BadRequest("Cannot delete food item with existing inventory. Remove inventory first.");
            }
            
            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();
            
            return NoContent();
        }
        
        private async Task<bool> FoodItemExists(int id)
        {
            return await _context.FoodItems.AnyAsync(e => e.ItemID == id);
        }
    }