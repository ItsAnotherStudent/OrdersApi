using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using OrdersApi.Data;

#nullable disable

namespace OrdersApi.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.3")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("OrdersApi.Models.Order", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");

            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(entity.Property<int>("Id"));

            entity.Property<string>("Department")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("character varying(200)");

            entity.Property<DateOnly>("OrderDate")
                .HasColumnType("date");

            entity.HasKey("Id");

            entity.ToTable("Orders", (string)null);

            entity.HasData(
                new { Id = 1, Department = "Цех №1", OrderDate = new DateOnly(2026, 5, 25) },
                new { Id = 2, Department = "Склад готовой продукции", OrderDate = new DateOnly(2026, 5, 26) });
        });

        modelBuilder.Entity("OrdersApi.Models.OrderItem", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("integer");

            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(entity.Property<int>("Id"));

            entity.Property<string>("Nomenclature")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("character varying(200)");

            entity.Property<int>("OrderId")
                .HasColumnType("integer");

            entity.Property<decimal>("Quantity")
                .HasColumnType("numeric(18,2)");

            entity.Property<string>("Unit")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("character varying(50)");

            entity.HasKey("Id");

            entity.HasIndex("OrderId");

            entity.ToTable("OrderItems", (string)null, table =>
            {
                table.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0");
            });

            entity.HasData(
                new { Id = 1, Nomenclature = "Профиль алюминиевый", OrderId = 1, Quantity = 100m, Unit = "шт" },
                new { Id = 2, Nomenclature = "Крепежный комплект", OrderId = 1, Quantity = 50m, Unit = "шт" },
                new { Id = 3, Nomenclature = "Кабель силовой", OrderId = 2, Quantity = 25m, Unit = "м" });
        });

        modelBuilder.Entity("OrdersApi.Models.OrderItem", entity =>
        {
            entity.HasOne("OrdersApi.Models.Order", "Order")
                .WithMany("Items")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.Navigation("Order");
        });

        modelBuilder.Entity("OrdersApi.Models.Order", entity =>
        {
            entity.Navigation("Items");
        });
    }
}
