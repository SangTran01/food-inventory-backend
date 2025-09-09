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
                    ItemId = f.ItemId,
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
        public async Task<ActionResult<FoodItemDto>> GetFoodItem(int id)
        {
            var foodItem = await _context.FoodItems
                .Where(f => f.ItemId == id)
                .Select(f => new FoodItemDto
                {
                    ItemId = f.ItemId,
                    ItemName = f.ItemName,
                    Category = f.Category,
                    UnitPrice = f.UnitPrice,
                    RequiresColdStorage = f.RequiresColdStorage
                })
                .FirstOrDefaultAsync();
                
            if (foodItem == null)
            {
                return NotFound();
            }
            
            return Ok(foodItem);
        }
        
        // GET: api/fooditems/categories - Bonus endpoint
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<object>>> GetCategories()
        {
            var categories = await _context.Categories
                .Select(g => new {
                    CategoryId = g.CategoryID,
                    g.CategoryName,
                    g.Description
                })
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
                ItemId = foodItem.ItemId,
                ItemName = foodItem.ItemName,
                Category = foodItem.Category,
                UnitPrice = foodItem.UnitPrice,
                RequiresColdStorage = foodItem.RequiresColdStorage
            };
            
            return CreatedAtAction(nameof(GetFoodItem), new { id = foodItem.ItemId }, responseDto);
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

        return Ok(foodItem);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFoodItem(int id)
        {
            var foodItem = await _context.FoodItems.FindAsync(id);
            if (foodItem == null)
            {
                return NotFound();
            }
            
            _context.FoodItems.Remove(foodItem);
            await _context.SaveChangesAsync();
            
            return NoContent();
        }
        
        private async Task<bool> FoodItemExists(int id)
        {
            return await _context.FoodItems.AnyAsync(e => e.ItemId == id);
        }
    }