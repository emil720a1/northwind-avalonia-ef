using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace NorthwindEfDesktop.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialNorthwind : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CategoryName = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Description = table.Column<string>(type: "longtext", nullable: true),
                    Picture = table.Column<byte[]>(type: "longblob", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.CategoryID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "customerdemographics",
                columns: table => new
                {
                    CustomerTypeID = table.Column<string>(type: "char(10)", fixedLength: true, maxLength: 10, nullable: false),
                    CustomerDesc = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.CustomerTypeID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    CustomerID = table.Column<string>(type: "char(5)", fixedLength: true, maxLength: 5, nullable: false),
                    CompanyName = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    ContactName = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    ContactTitle = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true),
                    City = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Region = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    PostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    Country = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Phone = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true),
                    Fax = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.CustomerID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    LastName = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    FirstName = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Title = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    TitleOfCourtesy = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime(6)", maxLength: 6, nullable: true),
                    HireDate = table.Column<DateTime>(type: "datetime(6)", maxLength: 6, nullable: true),
                    Address = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true),
                    City = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Region = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    PostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    Country = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    HomePhone = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true),
                    Extension = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: true),
                    Photo = table.Column<byte[]>(type: "longblob", nullable: true),
                    Notes = table.Column<string>(type: "longtext", nullable: true),
                    ReportsTo = table.Column<int>(type: "int", nullable: true),
                    PhotoPath = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.EmployeeID);
                    table.ForeignKey(
                        name: "FK_Employees_Employees",
                        column: x => x.ReportsTo,
                        principalTable: "employees",
                        principalColumn: "EmployeeID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "region",
                columns: table => new
                {
                    RegionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    RegionDescription = table.Column<string>(type: "char(50)", fixedLength: true, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.RegionID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "shippers",
                columns: table => new
                {
                    ShipperID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CompanyName = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    Phone = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ShipperID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CompanyName = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    ContactName = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    ContactTitle = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true),
                    City = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Region = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    PostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    Country = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    Phone = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true),
                    Fax = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: true),
                    HomePage = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.SupplierID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "customercustomerdemo",
                columns: table => new
                {
                    CustomerID = table.Column<string>(type: "char(5)", fixedLength: true, maxLength: 5, nullable: false),
                    CustomerTypeID = table.Column<string>(type: "char(10)", fixedLength: true, maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => new { x.CustomerID, x.CustomerTypeID });
                    table.ForeignKey(
                        name: "FK_CustomerCustomerDemo",
                        column: x => x.CustomerTypeID,
                        principalTable: "customerdemographics",
                        principalColumn: "CustomerTypeID");
                    table.ForeignKey(
                        name: "FK_CustomerCustomerDemo_Customers",
                        column: x => x.CustomerID,
                        principalTable: "customers",
                        principalColumn: "CustomerID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "territories",
                columns: table => new
                {
                    TerritoryID = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    TerritoryDescription = table.Column<string>(type: "char(50)", fixedLength: true, maxLength: 50, nullable: false),
                    RegionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.TerritoryID);
                    table.ForeignKey(
                        name: "FK_Territories_Region",
                        column: x => x.RegionID,
                        principalTable: "region",
                        principalColumn: "RegionID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CustomerID = table.Column<string>(type: "char(5)", fixedLength: true, maxLength: 5, nullable: true),
                    EmployeeID = table.Column<int>(type: "int", nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime(6)", maxLength: 6, nullable: true),
                    RequiredDate = table.Column<DateTime>(type: "datetime(6)", maxLength: 6, nullable: true),
                    ShippedDate = table.Column<DateTime>(type: "datetime(6)", maxLength: 6, nullable: true),
                    ShipVia = table.Column<int>(type: "int", nullable: true),
                    Freight = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: true, defaultValueSql: "'0.0000'"),
                    ShipName = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true),
                    ShipAddress = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: true),
                    ShipCity = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    ShipRegion = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    ShipPostalCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    ShipCountry = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_Orders_Customers",
                        column: x => x.CustomerID,
                        principalTable: "customers",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Orders_Employees",
                        column: x => x.EmployeeID,
                        principalTable: "employees",
                        principalColumn: "EmployeeID");
                    table.ForeignKey(
                        name: "FK_Orders_Shippers",
                        column: x => x.ShipVia,
                        principalTable: "shippers",
                        principalColumn: "ShipperID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ProductName = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    QuantityPerUnit = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: true, defaultValueSql: "'0.0000'"),
                    UnitsInStock = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "'0'"),
                    UnitsOnOrder = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "'0'"),
                    ReorderLevel = table.Column<short>(type: "smallint", nullable: true, defaultValueSql: "'0'"),
                    Discontinued = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_Products_Categories",
                        column: x => x.CategoryID,
                        principalTable: "categories",
                        principalColumn: "CategoryID");
                    table.ForeignKey(
                        name: "FK_Products_Suppliers",
                        column: x => x.SupplierID,
                        principalTable: "suppliers",
                        principalColumn: "SupplierID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "employeeterritories",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false),
                    TerritoryID = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => new { x.EmployeeID, x.TerritoryID });
                    table.ForeignKey(
                        name: "FK_EmployeeTerritories_Employees",
                        column: x => x.EmployeeID,
                        principalTable: "employees",
                        principalColumn: "EmployeeID");
                    table.ForeignKey(
                        name: "FK_EmployeeTerritories_Territories",
                        column: x => x.TerritoryID,
                        principalTable: "territories",
                        principalColumn: "TerritoryID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "order details",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    Quantity = table.Column<short>(type: "smallint", nullable: false, defaultValueSql: "'1'"),
                    Discount = table.Column<float>(type: "float(24,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PRIMARY", x => new { x.OrderID, x.ProductID });
                    table.ForeignKey(
                        name: "FK_Order_Details_Orders",
                        column: x => x.OrderID,
                        principalTable: "orders",
                        principalColumn: "OrderID");
                    table.ForeignKey(
                        name: "FK_Order_Details_Products",
                        column: x => x.ProductID,
                        principalTable: "products",
                        principalColumn: "ProductID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "FK_CustomerCustomerDemo",
                table: "customercustomerdemo",
                column: "CustomerTypeID");

            migrationBuilder.CreateIndex(
                name: "FK_Employees_Employees",
                table: "employees",
                column: "ReportsTo");

            migrationBuilder.CreateIndex(
                name: "FK_EmployeeTerritories_Territories",
                table: "employeeterritories",
                column: "TerritoryID");

            migrationBuilder.CreateIndex(
                name: "FK_Order_Details_Products",
                table: "order details",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "FK_Orders_Customers",
                table: "orders",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "FK_Orders_Employees",
                table: "orders",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "FK_Orders_Shippers",
                table: "orders",
                column: "ShipVia");

            migrationBuilder.CreateIndex(
                name: "FK_Products_Categories",
                table: "products",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "FK_Products_Suppliers",
                table: "products",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "FK_Territories_Region",
                table: "territories",
                column: "RegionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "customercustomerdemo");

            migrationBuilder.DropTable(
                name: "employeeterritories");

            migrationBuilder.DropTable(
                name: "order details");

            migrationBuilder.DropTable(
                name: "customerdemographics");

            migrationBuilder.DropTable(
                name: "territories");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "region");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "shippers");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "suppliers");
        }
    }
}
