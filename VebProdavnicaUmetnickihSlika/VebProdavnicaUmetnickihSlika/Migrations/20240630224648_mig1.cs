using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VebProdavnicaUmetnickihSlika.Migrations
{
    /// <inheritdoc />
    public partial class mig1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    AdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.AdminId);
                    table.CheckConstraint("CHK_Admin_Role", "Role IN (0)");
                });

            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    ArtistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArtistFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ArtistLastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.ArtistId);
                });

            migrationBuilder.CreateTable(
                name: "ArtPeriods",
                columns: table => new
                {
                    ArtPeriodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArtPeriodName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtPeriods", x => x.ArtPeriodId);
                });

            migrationBuilder.CreateTable(
                name: "CoverTypes",
                columns: table => new
                {
                    CoverTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoverTypes", x => x.CoverTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salt = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                    table.CheckConstraint("CHK_Customer_Role", "Role IN (1)");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ListPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price5 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price10 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Technique = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantityOnStock = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ArtPeriodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoverTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArtistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_ArtPeriods_ArtPeriodId",
                        column: x => x.ArtPeriodId,
                        principalTable: "ArtPeriods",
                        principalColumn: "ArtPeriodId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "ArtistId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_CoverTypes_CoverTypeId",
                        column: x => x.CoverTypeId,
                        principalTable: "CoverTypes",
                        principalColumn: "CoverTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderHeaders",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShippingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OrderTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderStatus = table.Column<int>(type: "int", nullable: true),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    PaymentStatus = table.Column<int>(type: "int", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentIntentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Carrier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StreetAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderHeaders", x => x.OrderId);
                    table.CheckConstraint("CHK_Order_PaymentMethod", "PaymentMethod IN (0,1,2)");
                    table.CheckConstraint("CHK_Order_PaymentStatus", "PaymentStatus IN (0,1,2)");
                    table.CheckConstraint("CHK_Order_Status", "OrderStatus IN (0,1,2,3,4,5)");
                    table.ForeignKey(
                        name: "FK_OrderHeaders_Admins_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Admins",
                        principalColumn: "AdminId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderHeaders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_OrderHeaders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "OrderHeaders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "AdminId", "City", "Email", "FirstName", "LastName", "Password", "PhoneNumber", "PostalCode", "Role", "Salt", "State", "StreetAddress", "UserName" },
                values: new object[,]
                {
                    { new Guid("52436e2e-38b0-4f4b-9469-86b6e0f71f56"), "Beograd", "markomarkovic@gmail.com", "Marko", "Markovic", "password", "0111234567", "11000", 0, "salt", "Serbia", "Knez Mihailova 13", "MarkoMarkovic" },
                    { new Guid("88436e2e-38b0-4f4b-9469-86b6e0f71f56"), "Beograd", "milanmilanovic@gmail.com", "Milan", "Milanovic", "password", "0111234567", "11000", 0, "salt", "Serbia", "Knez Mihailova 13", "MilanMilanovic" }
                });

            migrationBuilder.InsertData(
                table: "ArtPeriods",
                columns: new[] { "ArtPeriodId", "ArtPeriodName", "EndDate", "StartDate" },
                values: new object[] { new Guid("68272436-86d1-49cb-b892-54765629a063"), "Renaissance", new DateTime(1600, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1400, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "ArtistId", "ArtistFirstName", "ArtistLastName", "DateOfBirth", "Desc", "ImageUrl" },
                values: new object[,]
                {
                    { new Guid("8f59ebdc-1d1d-4a01-8de1-8d25a903d1d4"), "Michelangelo", "Buonarroti", new DateTime(1475, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michelangelo Buonarroti, an Italian sculptor, painter, and architect, was born on March 6, 1475, in Caprese, Italy. Renowned for his iconic sculptures such as \"David\" and the \"Pietà,\" as well as his breathtaking frescoes in the Sistine Chapel, Michelangelo is celebrated as one of the greatest artists of the Italian Renaissance. His works embody unparalleled skill, emotional intensity, and a profound understanding of human anatomy. Michelangelo's artistic legacy continues to captivate and inspire countless individuals around the world.", "https://cdn.britannica.com/46/75046-050-0973B0E8/Michelangelo.jpg" },
                    { new Guid("b452a2a9-7b61-4322-9965-84446d1f6ef0"), "Claude", "Monet", new DateTime(1840, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Claude Monet (14.11.1840. - 05.12.1926.) was a French painter and founder of impressionism painting who is seen as a key precursor to modernism, especially in his attempts to paint nature as he perceived it. During his long career, he was the most consistent and prolific practitioner of impressionism's philosophy of expressing one's perceptions of nature, especially as applied to plein air (outdoor) landscape painting. The term \"Impressionism\" is derived from the title of his painting Impression, soleil levant, exhibited in 1874 (the exhibition of rejects) initiated by Monet and his associates as an alternative to the Salon.", "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a4/Claude_Monet_1899_Nadar_crop.jpg/220px-Claude_Monet_1899_Nadar_crop.jpg" },
                    { new Guid("c127dd32-9958-4922-803e-8a157e79f1c5"), "Leonardo", "da Vinci", new DateTime(1452, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Leonardo da Vinci, a Renaissance polymath born on April 15, 1452, in Vinci, Italy, is renowned for his remarkable contributions to various fields including art, science, and engineering. His masterpieces, such as the iconic \"Mona Lisa\" and \"The Last Supper,\" reflect his unparalleled skill and creativity in the realm of visual arts. Beyond his artistic prowess, da Vinci's innovative ideas and inventions continue to inspire and influence generations to this day. He passed away on May 2, 1519, leaving behind a legacy that transcends time and disciplines.", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSyHfVbRa7fOzbIpvWSyQ274tIK9Tc3zTB5lg&s" }
                });

            migrationBuilder.InsertData(
                table: "CoverTypes",
                columns: new[] { "CoverTypeId", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"), "Wooden frame", "Wood" },
                    { new Guid("7d9b98af-6c30-4a29-860d-540df012c67e"), "Metal frame", "Metal" },
                    { new Guid("f4ee79bf-9b4a-4cf5-a66f-2e2f94e0cb17"), "Plastic frame", "Plastic" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "City", "Email", "FirstName", "LastName", "Password", "PhoneNumber", "PostalCode", "Role", "Salt", "State", "StreetAddress", "UserName" },
                values: new object[] { new Guid("90a3b671-6489-4984-b40d-ec38e8c579aa"), "Novi Sad", "stefanstefanovic@gmail.com", "Stefan", "Stefanovic", "password2", "01112346234", "22000", 1, "salt2", "Serbia", "Trg Mladenaca 47", "StefanStefanovic" });

            migrationBuilder.InsertData(
                table: "OrderHeaders",
                columns: new[] { "OrderId", "AdminId", "Carrier", "City", "CustomerId", "OrderDate", "OrderStatus", "OrderTotal", "PaymentDate", "PaymentIntentId", "PaymentMethod", "PaymentStatus", "PhoneNumber", "PostalCode", "ShippingDate", "State", "StreetAddress", "TrackingNumber" },
                values: new object[] { new Guid("dda25e9a-8d2f-4b1b-99ff-8b1454b6f455"), new Guid("52436e2e-38b0-4f4b-9469-86b6e0f71f56"), "DHL Express", "Novi Sad", new Guid("90a3b671-6489-4984-b40d-ec38e8c579aa"), new DateTime(2024, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 62000m, new DateTime(2024, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 1, "01112346234", "22000", new DateTime(2024, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Serbia", "Trg Mladenaca 47", "DHLEXP123456" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "ArtPeriodId", "ArtistId", "Code", "CoverTypeId", "Description", "ImageUrl", "ListPrice", "Price", "Price10", "Price5", "ProductName", "QuantityOnStock", "Technique" },
                values: new object[,]
                {
                    { new Guid("2a29c6e1-3003-4bb7-a628-9bb632cf0e30"), new Guid("68272436-86d1-49cb-b892-54765629a063"), new Guid("b452a2a9-7b61-4322-9965-84446d1f6ef0"), "KM024", new Guid("f4ee79bf-9b4a-4cf5-a66f-2e2f94e0cb17"), "Painting by Claude Monet", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/59/Monet_-_Impression%2C_Sunrise.jpg/450px-Monet_-_Impression%2C_Sunrise.jpg", 35000m, 31000m, 21200m, 26500m, "Sunrise", 10, "Impressionistic technique" },
                    { new Guid("6c2ab8b4-fac4-4f33-a49b-7e8e06e868a6"), new Guid("68272436-86d1-49cb-b892-54765629a063"), new Guid("c127dd32-9958-4922-803e-8a157e79f1c5"), "DV003", new Guid("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"), "Painting by Michelangelo", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5b/Michelangelo_-_Creation_of_Adam_%28cropped%29.jpg/405px-Michelangelo_-_Creation_of_Adam_%28cropped%29.jpg", 7000m, 6500m, 3300m, 4000m, "The Creation of Adam", 10, "Oil on canvas" },
                    { new Guid("afe7e36e-3b41-4d87-ba86-5b9c4b4c91d9"), new Guid("68272436-86d1-49cb-b892-54765629a063"), new Guid("c127dd32-9958-4922-803e-8a157e79f1c5"), "ML001", new Guid("3bf7e1b8-0d38-4f03-91c1-8b5b3c7c8750"), "Painting by da Vinci", "https://upload.wikimedia.org/wikipedia/commons/thumb/e/ec/Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg/450px-Mona_Lisa%2C_by_Leonardo_da_Vinci%2C_from_C2RMF_retouched.jpg", 110000m, 100000m, 60000m, 90000m, "Mona Lisa", 10, "Oil on canvas" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity" },
                values: new object[] { new Guid("59fb5fa1-2b76-4aae-9fae-d1b88c5d9b77"), new Guid("dda25e9a-8d2f-4b1b-99ff-8b1454b6f455"), new Guid("2a29c6e1-3003-4bb7-a628-9bb632cf0e30"), 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Admins_Email",
                table: "Admins",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Admins_UserName",
                table: "Admins",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UserName",
                table: "Customers",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderHeaders_AdminId",
                table: "OrderHeaders",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderHeaders_CustomerId",
                table: "OrderHeaders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ArtistId",
                table: "Products",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ArtPeriodId",
                table: "Products",
                column: "ArtPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CoverTypeId",
                table: "Products",
                column: "CoverTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "OrderHeaders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "ArtPeriods");

            migrationBuilder.DropTable(
                name: "Artists");

            migrationBuilder.DropTable(
                name: "CoverTypes");
        }
    }
}
