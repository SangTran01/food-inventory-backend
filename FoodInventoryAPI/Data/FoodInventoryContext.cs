using FoodInventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodInventoryAPI.Data;

public class FoodInventoryContext : DbContext
{
    public FoodInventoryContext(DbContextOptions<FoodInventoryContext> options) : base(options)
    {
    }
        
    public DbSet<FoodItem> FoodItems { get; set; }
    public DbSet<Inventory> Inventory { get; set; }
        
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
            
        // Configure the relationship (optional - EF can figure this out)
        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.FoodItem)
            .WithMany(f => f.InventoryRecords)
            .HasForeignKey(i => i.ItemID);
                
        // Configure decimal precision
        modelBuilder.Entity<FoodItem>()
            .Property(f => f.UnitPrice)
            .HasPrecision(8, 2);
    }
}