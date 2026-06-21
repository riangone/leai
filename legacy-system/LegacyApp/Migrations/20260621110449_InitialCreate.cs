using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LegacyApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InvoiceNo = table.Column<string>(type: "TEXT", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierName = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: false),
                    ContactPerson = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderNo = table.Column<string>(type: "TEXT", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierName = table.Column<string>(type: "TEXT", nullable: false),
                    ItemName = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Remarks = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "Id", "Amount", "DueDate", "InvoiceDate", "InvoiceNo", "Status", "SupplierId", "SupplierName", "TaxAmount", "TotalAmount" },
                values: new object[,]
                {
                    { 1, 25000m, new DateTime(2024, 2, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-2024-0001", "支払済", 1, "山田商事株式会社", 2500m, 27500m },
                    { 2, 7500m, new DateTime(2024, 2, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-2024-0002", "未払い", 2, "鈴木工業株式会社", 750m, 8250m }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "Code", "ContactPerson", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "東京都千代田区丸の内1-1-1", "S001", "山田太郎", "yamada@yamada-shoji.co.jp", "山田商事株式会社", "03-1234-5678" },
                    { 2, "大阪府大阪市北区梅田2-2-2", "S002", "鈴木花子", "suzuki@suzuki-kogyo.co.jp", "鈴木工業株式会社", "06-2345-6789" },
                    { 3, "愛知県名古屋市中区栄3-3-3", "S003", "田中一郎", "tanaka@tanaka-bussan.co.jp", "田中物産株式会社", "052-3456-7890" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "ItemName", "OrderDate", "OrderNo", "Quantity", "Remarks", "Status", "SupplierId", "SupplierName", "TotalAmount", "UnitPrice" },
                values: new object[,]
                {
                    { 1, "A4用紙 500枚×5束", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0001", 10, "", "完了", 1, "山田商事株式会社", 25000m, 2500m },
                    { 2, "ボールペン（黒）100本入り", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0002", 5, "", "処理中", 2, "鈴木工業株式会社", 7500m, 1500m },
                    { 3, "クリアファイル A4 50枚", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0003", 20, "", "未処理", 3, "田中物産株式会社", 16000m, 800m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_SupplierId",
                table: "Orders",
                column: "SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
