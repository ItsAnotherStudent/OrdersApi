using Microsoft.EntityFrameworkCore;
using OrdersApi.Models;

namespace OrdersApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(order => order.Id);
            entity.Property(order => order.OrderDate).IsRequired();
            entity.Property(order => order.Department).IsRequired().HasMaxLength(200);
            entity.HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems", table =>
                table.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0"));
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Nomenclature).IsRequired().HasMaxLength(200);
            entity.Property(item => item.Quantity).HasColumnType("numeric(18,2)").IsRequired();
            entity.Property(item => item.Unit).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, OrderDate = new DateOnly(2026, 5, 25), Department = "Цех №1" },
            new Order { Id = 2, OrderDate = new DateOnly(2026, 5, 26), Department = "Склад готовой продукции" });

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, Nomenclature = "Профиль алюминиевый", Quantity = 100, Unit = "шт" },
            new OrderItem { Id = 2, OrderId = 1, Nomenclature = "Крепежный комплект", Quantity = 50, Unit = "шт" },
            new OrderItem { Id = 3, OrderId = 2, Nomenclature = "Кабель силовой", Quantity = 25, Unit = "м" });
    }
}
