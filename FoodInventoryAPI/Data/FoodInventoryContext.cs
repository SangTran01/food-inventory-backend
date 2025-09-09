using FoodInventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodInventoryAPI.Data;

public class FoodInventoryContext : DbContext
{
    public FoodInventoryContext(DbContextOptions<FoodInventoryContext> options) : base(options)
    {
    }
        
    public DbSet<FoodItem> FoodItems { get; set; }
    public DbSet<Category> Categories { get; set; }
        
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
                
        // Configure decimal precision
        modelBuilder.Entity<FoodItem>()
            .Property(f => f.UnitPrice)
            .HasPrecision(8, 2);
    }
}