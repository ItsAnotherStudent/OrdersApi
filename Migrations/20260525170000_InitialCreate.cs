using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using OrdersApi.Data;

#nullable disable

namespace OrdersApi.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20260525170000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OrderDate = table.Column<DateOnly>(type: "date", nullable: false),
                Department = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OrderId = table.Column<int>(type: "integer", nullable: false),
                Nomenclature = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.Id);
                table.CheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0");
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql("""
            INSERT INTO "Orders" ("Id", "Department", "OrderDate")
            VALUES
                (1, 'Цех №1', DATE '2026-05-25'),
                (2, 'Склад готовой продукции', DATE '2026-05-26');

            INSERT INTO "OrderItems" ("Id", "Nomenclature", "OrderId", "Quantity", "Unit")
            VALUES
                (1, 'Профиль алюминиевый', 1, 100, 'шт'),
                (2, 'Крепежный комплект', 1, 50, 'шт'),
                (3, 'Кабель силовой', 2, 25, 'м');

            SELECT setval('"Orders_Id_seq"', (SELECT MAX("Id") FROM "Orders"));
            SELECT setval('"OrderItems_Id_seq"', (SELECT MAX("Id") FROM "OrderItems"));
            """);

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderId",
            table: "OrderItems",
            column: "OrderId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "OrderItems");
        migrationBuilder.DropTable(name: "Orders");
    }
}
